using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Mora.API.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Application.Features.Catalog;
using Mora.Domain.Entities;
using Mora.Domain.Enums;

namespace Mora.API.Endpoints;

public static partial class AiEndpoints
{
    public sealed record AiChatRequest(string Message, string? CurrentProductId = null);
    public sealed record AiGenerateCopyRequest(string Name, string? BrandName = null, string? CategoryName = null, decimal? Price = null);

    public static IEndpointRouteBuilder MapAiEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/ai").WithTags("AI");

        // 1. Smart Recommendations & Frequently Bought Together (Collaborative + Content-Based)
        group.MapGet("/recommendations", async (
            long? productId,
            int limit,
            IApplicationDbContext db,
            CancellationToken ct) =>
        {
            var take = Math.Clamp(limit <= 0 ? 4 : limit, 1, 12);
            var activeProducts = await db.Products
                .AsNoTracking()
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .Where(p => p.Status == ProductStatus.Active && p.Stock > 0)
                .ToListAsync(ct);

            if (activeProducts.Count == 0)
                return Results.Ok(new { strategy = "empty", items = Array.Empty<ProductResponse>() });

            if (!productId.HasValue)
            {
                var topPicks = activeProducts
                    .OrderByDescending(p => p.Featured)
                    .ThenByDescending(p => p.Rating * Math.Log(p.ReviewCount + 2))
                    .Take(take)
                    .Select(p => p.ToResponse())
                    .ToList();
                return Results.Ok(new { strategy = "trending", items = topPicks });
            }

            var target = activeProducts.FirstOrDefault(p => p.Id == productId.Value);

            // Co-purchase frequency from OrderItems
            var orderIdsWithTarget = await db.OrderItems
                .AsNoTracking()
                .Where(oi => oi.ProductId == productId.Value)
                .Select(oi => oi.OrderId)
                .Distinct()
                .ToListAsync(ct);

            var coPurchaseCounts = orderIdsWithTarget.Count > 0
                ? await db.OrderItems
                    .AsNoTracking()
                    .Where(oi => orderIdsWithTarget.Contains(oi.OrderId) && oi.ProductId != productId.Value)
                    .GroupBy(oi => oi.ProductId)
                    .Select(g => new { ProductId = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.ProductId, x => x.Count, ct)
                : new Dictionary<long, int>();

            var scored = activeProducts
                .Where(p => p.Id != productId.Value)
                .Select(p =>
                {
                    double score = 0;
                    if (coPurchaseCounts.TryGetValue(p.Id, out var coCount))
                        score += coCount * 10.0;

                    if (target is not null)
                    {
                        if (p.CategoryId == target.CategoryId) score += 5.0;
                        if (p.BrandId == target.BrandId) score += 2.5;
                        var sharedTags = p.Tags.Intersect(target.Tags, StringComparer.OrdinalIgnoreCase).Count();
                        score += sharedTags * 1.5;

                        if (target.Price > 0)
                        {
                            var ratio = (double)Math.Abs(p.Price - target.Price) / (double)target.Price;
                            if (ratio <= 0.35) score += 2.0;
                        }
                    }

                    score += p.Rating * 0.5 + (p.IsBestSeller ? 1.0 : 0.0);
                    return new { Product = p, Score = score };
                })
                .OrderByDescending(x => x.Score)
                .Take(take)
                .Select(x => x.Product.ToResponse())
                .ToList();

            var strategy = coPurchaseCounts.Count > 0 ? "frequently_bought_together" : "similar_items";
            return Results.Ok(new { strategy, items = scored });
        })
        .WithSummary("Get AI product recommendations (co-purchase + similarity)")
        .AllowAnonymous();

        // 2. Natural-Language & Typo-Tolerant Smart Search
        group.MapGet("/smart-search", async (
            string? q,
            int limit,
            IApplicationDbContext db,
            CancellationToken ct) =>
        {
            var rawQuery = q?.Trim() ?? string.Empty;
            var take = Math.Clamp(limit <= 0 ? 24 : limit, 1, 50);

            var parsed = ParseNaturalQuery(rawQuery);
            var activeProducts = await db.Products
                .AsNoTracking()
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .Where(p => p.Status == ProductStatus.Active)
                .ToListAsync(ct);

            var filtered = activeProducts.AsEnumerable();
            if (parsed.MaxPrice.HasValue)
                filtered = filtered.Where(p => p.Price <= parsed.MaxPrice.Value);
            if (parsed.MinPrice.HasValue)
                filtered = filtered.Where(p => p.Price >= parsed.MinPrice.Value);
            if (parsed.MinRating.HasValue)
                filtered = filtered.Where(p => p.Rating >= parsed.MinRating.Value);
            if (parsed.InStockOnly)
                filtered = filtered.Where(p => p.Stock > 0);

            var tokens = parsed.CleanTerms
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(t => t.Length >= 2)
                .ToList();

            var scored = filtered
                .Select(p => new { Product = p, Score = ScoreProductMatch(p, tokens) })
                .Where(x => tokens.Count == 0 || x.Score > 0)
                .OrderByDescending(x => x.Score)
                .ThenByDescending(x => x.Product.Rating)
                .Take(take)
                .Select(x => x.Product.ToResponse())
                .ToList();

            return Results.Ok(new
            {
                query = rawQuery,
                intent = new
                {
                    cleanTerms = parsed.CleanTerms,
                    maxPrice = parsed.MaxPrice,
                    minPrice = parsed.MinPrice,
                    minRating = parsed.MinRating,
                    inStockOnly = parsed.InStockOnly
                },
                items = scored
            });
        })
        .WithSummary("Natural-language and typo-tolerant smart product search")
        .AllowAnonymous();

        // 3. AI Shopping Assistant Chat
        group.MapPost("/chat", async (
            AiChatRequest request,
            IApplicationDbContext db,
            IAiTextService ai,
            CancellationToken ct) =>
        {
            var message = request.Message?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(message))
                return Results.BadRequest(new { message = "Please enter a question." });

            var parsed = ParseNaturalQuery(message);
            var tokens = parsed.CleanTerms
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(t => t.Length >= 2)
                .ToList();

            var activeProducts = await db.Products
                .AsNoTracking()
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .Where(p => p.Status == ProductStatus.Active)
                .ToListAsync(ct);

            var categoryNames = await db.Categories.AsNoTracking().Select(c => c.Name).ToListAsync(ct);
            var brandNames = await db.Brands.AsNoTracking().Where(b => b.Active).Select(b => b.Name).ToListAsync(ct);

            var lower = message.ToLowerInvariant();
            var isAppPolicyQuestion = IsStoreOrAppQuestion(lower);

            var candidates = activeProducts.AsEnumerable();
            if (parsed.MaxPrice.HasValue) candidates = candidates.Where(p => p.Price <= parsed.MaxPrice.Value);
            if (parsed.MinPrice.HasValue) candidates = candidates.Where(p => p.Price >= parsed.MinPrice.Value);
            if (parsed.MinRating.HasValue) candidates = candidates.Where(p => p.Rating >= parsed.MinRating.Value);

            List<ProductResponse> matched;
            if (isAppPolicyQuestion && !parsed.MaxPrice.HasValue && !parsed.MinPrice.HasValue && !parsed.MinRating.HasValue)
            {
                matched = [];
            }
            else if (lower.Contains("cheapest") || lower.Contains("lowest price") || lower.Contains("budget"))
            {
                matched = candidates.OrderBy(p => p.Price).Take(3).Select(p => p.ToResponse()).ToList();
            }
            else if (lower.Contains("expensive") || lower.Contains("premium") || lower.Contains("luxury"))
            {
                matched = candidates.OrderByDescending(p => p.Price).Take(3).Select(p => p.ToResponse()).ToList();
            }
            else if (lower.Contains("deal") || lower.Contains("sale") || (lower.Contains("discount") && tokens.Count <= 1))
            {
                matched = candidates.Where(p => (p.DiscountPercent ?? 0) > 0).OrderByDescending(p => p.DiscountPercent).Take(3).Select(p => p.ToResponse()).ToList();
            }
            else if (lower.Contains("new arrival") || lower.Contains("newest") || lower.Contains("latest"))
            {
                matched = candidates.OrderByDescending(p => p.IsNewArrival).ThenByDescending(p => p.CreatedAt).Take(3).Select(p => p.ToResponse()).ToList();
            }
            else if (lower.Contains("best seller") || lower.Contains("popular") || lower.Contains("trending"))
            {
                matched = candidates.OrderByDescending(p => p.IsBestSeller).ThenByDescending(p => p.ReviewCount).Take(3).Select(p => p.ToResponse()).ToList();
            }
            else
            {
                matched = candidates
                    .Select(p => new { Product = p, Score = ScoreProductMatch(p, tokens) })
                    .Where(x => tokens.Count == 0 || x.Score > 0)
                    .OrderByDescending(x => x.Score)
                    .ThenByDescending(x => x.Product.Rating)
                    .Take(3)
                    .Select(x => x.Product.ToResponse())
                    .ToList();
            }

            var catalogContext = matched.Count > 0
                ? string.Join("\n", matched.Select(p => $"- {p.Name} ({p.BrandName}, ₹{p.Price}, {p.Rating:F1}★, {p.CategoryName})"))
                : "No specific product match requested.";

            var systemPrompt = $"""
                You are MORA AI Assistant for the MORA Indian e-commerce platform.
                Be concise (2-4 sentences), friendly, and accurate.
                Store facts:
                - Categories: {string.Join(", ", categoryNames)}
                - Brands: {string.Join(", ", brandNames)}
                - Delivery: Free express delivery on orders ₹1,999+ (otherwise ₹99 standard). Check exact PIN delivery on any product page or top navbar.
                - Payments: UPI (GPay/PhonePe), Credit/Debit Cards, NetBanking, Cash on Delivery (COD). All prices are GST-inclusive.
                - Coupons: Apply promo codes on the Checkout page (e.g., MORA10 for 10% off, WELCOME500 for ₹500 off orders ₹2,999+).
                - Buy Now vs Bag: Use 'Buy Now' for direct checkout or 'Add to Bag' to shop multiple items; 'Move to Wishlist' is available in Bag.
                - Orders & Returns: Track orders in Account → Orders; 14-day easy returns/exchanges in Account → Returns.
                - Account & Support: Register/Sign in at /auth/login, reset password at /auth/forgot-password, manage addresses in Account → Addresses, contact support at /contact or /faq.
                """;

            var llmReply = await ai.GenerateAsync(
                systemPrompt,
                $"User question: {message}\nMatching products:\n{catalogContext}",
                ct);

            var reply = llmReply ?? BuildBuiltinChatReply(message, parsed, matched, categoryNames, brandNames);
            return Results.Ok(new { reply, products = matched });
        })
        .WithSummary("AI shopping assistant chat with live catalog recommendations")
        .AllowAnonymous();

        // 4. Admin AI Product Copy & SEO Generator
        group.MapPost("/generate-copy", async (
            AiGenerateCopyRequest request,
            IAiTextService ai,
            CancellationToken ct) =>
        {
            var name = request.Name?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
                return Results.BadRequest(new { message = "Product name is required." });

            var brand = string.IsNullOrWhiteSpace(request.BrandName) ? "MORA Studio" : request.BrandName.Trim();
            var category = string.IsNullOrWhiteSpace(request.CategoryName) ? "Lifestyle" : request.CategoryName.Trim();
            var priceText = request.Price.HasValue ? $"₹{request.Price.Value:N0}" : "competitive pricing";

            var systemPrompt = """
                You are an e-commerce copywriter. Return ONLY valid JSON with keys:
                shortDescription (max 140 chars), description (2-3 sentences), seoTitle (max 60 chars), seoDescription (max 155 chars), tags (array of 4 short lowercase strings).
                """;

            var llmRaw = await ai.GenerateAsync(
                systemPrompt,
                $"Product: {name}\nBrand: {brand}\nCategory: {category}\nPrice: {priceText}",
                ct);

            if (!string.IsNullOrWhiteSpace(llmRaw))
            {
                try
                {
                    var cleaned = llmRaw.Trim().Trim('`');
                    if (cleaned.StartsWith("json", StringComparison.OrdinalIgnoreCase))
                        cleaned = cleaned[4..].Trim();

                    using var doc = JsonDocument.Parse(cleaned);
                    var root = doc.RootElement;
                    return Results.Ok(new
                    {
                        shortDescription = root.TryGetProperty("shortDescription", out var sd) ? sd.GetString() : null,
                        description = root.TryGetProperty("description", out var d) ? d.GetString() : null,
                        seoTitle = root.TryGetProperty("seoTitle", out var st) ? st.GetString() : null,
                        seoDescription = root.TryGetProperty("seoDescription", out var sdesc) ? sdesc.GetString() : null,
                        tags = root.TryGetProperty("tags", out var tg) && tg.ValueKind == JsonValueKind.Array
                            ? tg.EnumerateArray().Select(x => x.GetString() ?? "").Where(x => x.Length > 0).ToArray()
                            : Array.Empty<string>()
                    });
                }
                catch
                {
                    // Fall back to deterministic copy generator if JSON parse fails
                }
            }

            var shortDesc = $"{brand} {name} — crafted for everyday {category.ToLowerInvariant()} performance and lasting comfort.";
            var fullDesc = $"Elevate your daily routine with the {name} by {brand}. Thoughtfully engineered in the {category} collection, it combines durable materials, ergonomic design, and reliable performance at {priceText}. Backed by MORA's quality assurance and 14-day hassle-free returns.";
            var seoTitle = $"{name} by {brand} | MORA {category}";
            if (seoTitle.Length > 60) seoTitle = seoTitle[..60];
            var seoDesc = $"Shop {name} from {brand} at MORA. Fast delivery, genuine warranty, and 14-day easy returns.";
            var tags = name.ToLowerInvariant()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Concat([brand.ToLowerInvariant(), category.ToLowerInvariant()])
                .Where(t => t.Length > 2)
                .Distinct()
                .Take(5)
                .ToArray();

            return Results.Ok(new
            {
                shortDescription = shortDesc,
                description = fullDesc,
                seoTitle,
                seoDescription = seoDesc,
                tags
            });
        })
        .WithSummary("Generate product descriptions, tags, and SEO metadata with AI")
        .RequireAuthorization(ServiceCollectionExtensions.PolicyCatalogStaff);

        // 5. AI Customer Review Summary
        group.MapGet("/products/{productId:long}/review-summary", async (
            long productId,
            IApplicationDbContext db,
            IAiTextService ai,
            CancellationToken ct) =>
        {
            var reviews = await db.Reviews
                .AsNoTracking()
                .Where(r => r.ProductId == productId && r.Status == ReviewStatus.Published)
                .OrderByDescending(r => r.HelpfulCount)
                .ThenByDescending(r => r.CreatedAt)
                .ToListAsync(ct);

            if (reviews.Count == 0)
            {
                return Results.Ok(new
                {
                    hasReviews = false,
                    sentiment = "neutral",
                    summary = "No verified customer reviews yet.",
                    highlights = Array.Empty<string>()
                });
            }

            var avgRating = reviews.Average(r => r.Rating);
            var sentiment = avgRating >= 4.0 ? "positive" : avgRating >= 3.0 ? "mixed" : "critical";

            var reviewSnippet = string.Join("\n", reviews.Take(8).Select(r => $"- ({r.Rating}★) {r.Title}: {r.Comment}"));
            var llmSummary = await ai.GenerateAsync(
                "Summarize these product reviews in 2 concise sentences highlighting what buyers like most and any caveats.",
                reviewSnippet,
                ct);

            var highlights = ExtractReviewHighlights(reviews);
            var fallbackSummary = $"Customers rate this product {avgRating:F1}/5 across {reviews.Count} review(s). " +
                (highlights.Length > 0
                    ? $"Buyers frequently highlight {string.Join(", ", highlights)}."
                    : "Most buyers report solid overall satisfaction and build quality.");

            return Results.Ok(new
            {
                hasReviews = true,
                sentiment,
                averageRating = Math.Round(avgRating, 1),
                reviewCount = reviews.Count,
                summary = llmSummary ?? fallbackSummary,
                highlights
            });
        })
        .WithSummary("Summarize customer reviews with AI")
        .AllowAnonymous();

        return app;
    }

    private sealed record ParsedQueryIntent(
        string CleanTerms,
        decimal? MaxPrice,
        decimal? MinPrice,
        double? MinRating,
        bool InStockOnly);

    private static ParsedQueryIntent ParseNaturalQuery(string input)
    {
        var text = input;
        decimal? maxPrice = null;
        decimal? minPrice = null;
        double? minRating = null;
        bool inStockOnly = false;

        var underMatch = UnderPriceRegex().Match(text);
        if (underMatch.Success && decimal.TryParse(underMatch.Groups[1].Value, out var maxVal))
        {
            maxPrice = maxVal;
            text = text.Replace(underMatch.Value, " ");
        }

        var overMatch = OverPriceRegex().Match(text);
        if (overMatch.Success && decimal.TryParse(overMatch.Groups[1].Value, out var minVal))
        {
            minPrice = minVal;
            text = text.Replace(overMatch.Value, " ");
        }

        var ratingMatch = RatingRegex().Match(text);
        if (ratingMatch.Success && double.TryParse(ratingMatch.Groups[1].Value, out var rVal))
        {
            minRating = Math.Clamp(rVal, 1, 5);
            text = text.Replace(ratingMatch.Value, " ");
        }

        if (InStockRegex().IsMatch(text))
        {
            inStockOnly = true;
            text = InStockRegex().Replace(text, " ");
        }

        text = StopWordsRegex().Replace(text, " ");
        text = MultiSpaceRegex().Replace(text, " ").Trim();

        return new ParsedQueryIntent(text, maxPrice, minPrice, minRating, inStockOnly);
    }

    private static double ScoreProductMatch(Product p, List<string> tokens)
    {
        if (tokens.Count == 0) return p.Featured ? 2.0 : 1.0;

        var name = p.Name.ToLowerInvariant();
        var brand = p.Brand.Name.ToLowerInvariant();
        var category = p.Category.Name.ToLowerInvariant();
        var shortDesc = p.ShortDescription.ToLowerInvariant();
        var tags = string.Join(" ", p.Tags).ToLowerInvariant();
        var haystackWords = $"{name} {brand} {category} {tags}".Split([' ', '-', '_', ',', '&'], StringSplitOptions.RemoveEmptyEntries);

        double score = 0;
        int matchedTokens = 0;

        foreach (var token in tokens)
        {
            if (name.Contains(token)) { score += 5; matchedTokens++; continue; }
            if (brand.Contains(token) || category.Contains(token)) { score += 4; matchedTokens++; continue; }
            if (tags.Contains(token) || shortDesc.Contains(token)) { score += 2.5; matchedTokens++; continue; }

            // Typo-tolerance via Levenshtein distance (max 1 edit for 4-5 chars, max 2 edits for 6+ chars)
            var maxDist = token.Length >= 6 ? 2 : 1;
            if (token.Length >= 4 && haystackWords.Any(w => w.Length >= 4 && LevenshteinDistance(token, w) <= maxDist))
            {
                score += 1.5;
                matchedTokens++;
            }
        }

        return matchedTokens == 0 ? 0 : score + (matchedTokens == tokens.Count ? 3 : 0);
    }

    private static int LevenshteinDistance(string a, string b)
    {
        var n = a.Length;
        var m = b.Length;
        if (Math.Abs(n - m) > 2) return 3;

        var d = new int[n + 1, m + 1];
        for (int i = 0; i <= n; i++) d[i, 0] = i;
        for (int j = 0; j <= m; j++) d[0, j] = j;

        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= m; j++)
            {
                var cost = a[i - 1] == b[j - 1] ? 0 : 1;
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
            }
        }
        return d[n, m];
    }

    private static bool IsStoreOrAppQuestion(string lower) =>
        lower.Contains("return") || lower.Contains("refund") || lower.Contains("exchange") ||
        lower.Contains("shipping") || lower.Contains("delivery") || lower.Contains("pin") ||
        lower.Contains("payment") || lower.Contains("upi") || lower.Contains("cod") || lower.Contains("gst") || lower.Contains("card") ||
        lower.Contains("track") || lower.Contains("order") || lower.Contains("cancel") ||
        lower.Contains("coupon") || lower.Contains("promo") || lower.Contains("offer") ||
        lower.Contains("account") || lower.Contains("login") || lower.Contains("sign in") || lower.Contains("register") || lower.Contains("password") || lower.Contains("address") ||
        lower.Contains("wishlist") || lower.Contains("bag") || lower.Contains("cart") || lower.Contains("buy now") || lower.Contains("checkout") ||
        lower.Contains("categor") || lower.Contains("department") || lower.Contains("brand") ||
        lower.Contains("support") || lower.Contains("contact") || lower.Contains("help") || lower.Contains("faq") ||
        lower.Contains("admin") || lower.Contains("who are you") || lower is "hi" or "hello" or "hey";

    private static string BuildBuiltinChatReply(
        string message,
        ParsedQueryIntent parsed,
        List<ProductResponse> matched,
        List<string> categories,
        List<string> brands)
    {
        var lower = message.ToLowerInvariant();

        if (lower is "hi" or "hello" or "hey" || lower.Contains("who are you") || lower == "help")
            return "Hello! I'm MORA AI. You can ask me about products (e.g. 'headphones under 5000'), categories, brands, payment methods, order tracking, promo codes, delivery PINs, or returns!";

        if (lower.Contains("thank"))
            return "You're welcome! Let me know if you need help finding a product or checking any store policy.";

        if (lower.Contains("categor") || lower.Contains("department"))
            return categories.Count > 0
                ? $"MORA currently features {categories.Count} departments: {string.Join(", ", categories)}. Use the top department bar or 'More' menu to browse any of them!"
                : "Browse all departments from the top navigation bar or All Products page.";

        if (lower.Contains("brand"))
            return brands.Count > 0
                ? $"We carry products from {brands.Count} brands including {string.Join(", ", brands.Take(10))}. You can filter by brand on the Products page."
                : "You can filter products by brand on the All Products page.";

        if (lower.Contains("track") || (lower.Contains("order") && !lower.Contains("cancel") && !lower.Contains("minimum")) || lower.Contains("cancel"))
            return "You can view and track your orders in Account → My Orders (Placed → Confirmed → Processing → Shipped → Delivered). You can also cancel eligible orders or request returns from the Order Details page.";

        if (lower.Contains("payment") || lower.Contains("upi") || lower.Contains("cod") || lower.Contains("cash on delivery") || lower.Contains("card") || lower.Contains("gst"))
            return "MORA supports UPI (GPay / PhonePe), Credit & Debit Cards, NetBanking, and Cash on Delivery (COD) at Checkout. All product prices are inclusive of GST.";

        if (lower.Contains("return") || lower.Contains("refund") || lower.Contains("exchange"))
            return "MORA offers a 14-day easy return & exchange window on eligible items. Go to Account → Returns to submit a return request and track pickup/refund status.";

        if (lower.Contains("shipping") || lower.Contains("delivery") || lower.Contains("pin"))
            return "Orders of ₹1,999+ get free express delivery (otherwise ₹99 standard). Enter your 6-digit PIN code in the top navbar or on any product page to check city availability and delivery estimate.";

        if (lower.Contains("coupon") || lower.Contains("promo") || lower.Contains("offer"))
            return "Apply promo codes directly on the Checkout page (works for both Bag checkout and Buy Now)! Try MORA10 for 10% off or WELCOME500 for ₹500 off orders of ₹2,999+.";

        if (lower.Contains("wishlist") || lower.Contains("save for later"))
            return "Click the heart icon on any product to save it to your Wishlist, or use 'Move to Wishlist' on items in your Shopping Bag.";

        if (lower.Contains("buy now") || lower.Contains("checkout") || lower.Contains("cart") || lower.Contains("bag"))
            return "Click 'Add to Bag' to collect multiple items, or 'Buy Now' on a product page to go straight to Checkout (where you can select an address, payment method, and apply promo codes).";

        if (lower.Contains("login") || lower.Contains("sign in") || lower.Contains("register") || lower.Contains("password") || lower.Contains("account") || lower.Contains("address"))
            return "Sign in or create an account via Account → Sign In / Register. Use Forgot Password on the login page to reset your password, and manage saved shipping addresses in Account → Addresses.";

        if (lower.Contains("support") || lower.Contains("contact") || lower.Contains("faq") || lower.Contains("help"))
            return "Visit our FAQ page (/faq) for quick answers or Contact Support (/contact) to submit a support ticket — our team replies within 24 business hours.";

        if (lower.Contains("admin"))
            return "Staff with Admin, Catalog Manager, or Support roles can open the Admin Console from the top-right Account menu to manage products, Excel import/export, orders, inventory, customers, and coupons.";

        if (matched.Count > 0)
        {
            var priceNote = parsed.MaxPrice.HasValue ? $" under ₹{parsed.MaxPrice.Value:N0}" : "";
            return $"Here are top MORA picks{priceNote} matching your request ({string.Join(", ", matched.Select(m => m.Name))}). Click any item below to view details!";
        }

        return "I can help with products, categories, brands, order tracking, payments, coupons, delivery PINs, returns, or account questions. Try asking e.g. 'wireless headphones under 5000' or 'how do I track my order?'";
    }

    private static string[] ExtractReviewHighlights(List<Review> reviews)
    {
        var keywords = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["quality"] = "build quality",
            ["comfortable"] = "comfort",
            ["comfort"] = "comfort",
            ["battery"] = "battery life",
            ["fast"] = "fast delivery",
            ["sound"] = "sound clarity",
            ["fit"] = "great fit",
            ["value"] = "value for money",
            ["sturdy"] = "durability",
            ["lightweight"] = "lightweight feel",
            ["design"] = "clean design"
        };

        var counts = new Dictionary<string, int>();
        foreach (var r in reviews)
        {
            var combined = $"{r.Title} {r.Comment}".ToLowerInvariant();
            foreach (var (kw, label) in keywords)
            {
                if (combined.Contains(kw))
                    counts[label] = counts.GetValueOrDefault(label) + 1;
            }
        }

        return counts.OrderByDescending(kv => kv.Value).Take(3).Select(kv => kv.Key).ToArray();
    }

    [GeneratedRegex(@"(?:under|below|less\s+than|max|upto|up\s+to)\s*₹?\s*(\d+)", RegexOptions.IgnoreCase)]
    private static partial Regex UnderPriceRegex();

    [GeneratedRegex(@"(?:above|over|more\s+than|min)\s*₹?\s*(\d+)\s*(?!star)", RegexOptions.IgnoreCase)]
    private static partial Regex OverPriceRegex();

    [GeneratedRegex(@"(\d(?:\.\d)?)\s*(?:\+|★|stars?|rating)", RegexOptions.IgnoreCase)]
    private static partial Regex RatingRegex();

    [GeneratedRegex(@"\b(?:in\s+stock|available)\b", RegexOptions.IgnoreCase)]
    private static partial Regex InStockRegex();

    [GeneratedRegex(@"\b(?:show|me|find|get|for|with|and|the|best|good|i|want|need|buy|looking|please|products?|what|where|when|why|how|does|do|you|have|your|about|tell|explain|can|is|are|this|that|app|application|website|site|mora|store)\b", RegexOptions.IgnoreCase)]
    private static partial Regex StopWordsRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex MultiSpaceRegex();
}
