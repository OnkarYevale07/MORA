using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;
using Mora.Domain.Enums;

namespace Mora.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext db,
        IPasswordHasher passwordHasher,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        if (!await db.Users.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Seeding MORA core users, roles, and store configuration...");
            await SeedCoreAsync(db, passwordHasher, cancellationToken);
        }

        if (await db.Products.CountAsync(cancellationToken) < 100 ||
            await db.Categories.CountAsync(cancellationToken) < 12 ||
            await db.Brands.CountAsync(cancellationToken) < 12)
        {
            logger.LogInformation("Seeding MORA extended catalog & load-testing data...");
            await SeedExtendedCatalogAsync(db, cancellationToken);
        }

        if (await db.Users.CountAsync(u => u.Role == UserRole.Customer, cancellationToken) < 50)
        {
            logger.LogInformation("Seeding MORA bulk customer accounts for testing...");
            await SeedBulkCustomersAsync(db, passwordHasher, cancellationToken);
        }

        // Ensure existing products also have multiple gallery images for testing
        var allProducts = await db.Products
            .Include(p => p.Category)
            .ToListAsync(cancellationToken);
        var singleImageProducts = allProducts.Where(p => p.Images.Count < 2).ToList();
        if (singleImageProducts.Count > 0)
        {
            foreach (var prod in singleImageProducts)
            {
                var primary = prod.Images.FirstOrDefault() ?? "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=800";
                prod.Images = BuildGallery(primary, prod.Category?.Slug ?? "home-living");
                db.Entry(prod).Property(p => p.Images).IsModified = true;
            }
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private static async Task SeedCoreAsync(
        ApplicationDbContext db,
        IPasswordHasher passwordHasher,
        CancellationToken cancellationToken)
    {
        var roles = new List<RoleDefinition>
        {
            new()
            {
                Role = UserRole.Admin,
                Name = "Administrator",
                Description = "Full access to store settings, catalog, orders, customers, and team roles.",
                Permissions = ["catalog:write", "orders:write", "customers:write", "settings:write", "analytics:read", "roles:manage"]
            },
            new()
            {
                Role = UserRole.CatalogManager,
                Name = "Catalog Manager",
                Description = "Manage products, variants, categories, brands, inventory, and promotions.",
                Permissions = ["catalog:write", "inventory:write", "promotions:write", "analytics:read"]
            },
            new()
            {
                Role = UserRole.Support,
                Name = "Customer Support",
                Description = "View orders, update fulfillment status, process returns, and moderate reviews.",
                Permissions = ["orders:read", "orders:write", "returns:write", "reviews:moderate", "tickets:write"]
            },
            new()
            {
                Role = UserRole.Customer,
                Name = "Customer",
                Description = "Standard storefront shopper account.",
                Permissions = ["orders:own", "profile:own", "reviews:write"]
            }
        };
        db.RoleDefinitions.AddRange(roles);

        var adminUser = new User
        {
            FullName = "Kavya Sharma",
            Email = "admin@mora.store",
            Phone = "+91 98000 11223",
            PasswordHash = passwordHasher.Hash("Admin@123"),
            Role = UserRole.Admin,
            AvatarInitials = "KS",
            EmailVerified = true,
            NewsletterOptIn = false,
            OrderSmsAlerts = false
        };

        var catalogUser = new User
        {
            FullName = "Vikram Rao",
            Email = "catalog@mora.store",
            Phone = "+91 98000 22334",
            PasswordHash = passwordHasher.Hash("Catalog@123"),
            Role = UserRole.CatalogManager,
            AvatarInitials = "VR",
            EmailVerified = true,
            NewsletterOptIn = false,
            OrderSmsAlerts = false
        };

        var supportUser = new User
        {
            FullName = "Ananya Verma",
            Email = "support@mora.store",
            Phone = "+91 98000 33445",
            PasswordHash = passwordHasher.Hash("Support@123"),
            Role = UserRole.Support,
            AvatarInitials = "AV",
            EmailVerified = true,
            NewsletterOptIn = false,
            OrderSmsAlerts = false
        };

        var customerUser = new User
        {
            FullName = "Aarav Mehta",
            Email = "aarav.mehta@example.com",
            Phone = "+91 98765 43210",
            PasswordHash = passwordHasher.Hash("Customer@123"),
            Role = UserRole.Customer,
            AvatarInitials = "AM",
            EmailVerified = true,
            NewsletterOptIn = true,
            OrderSmsAlerts = true,
            Addresses =
            [
                new Address
                {
                    Label = "Home",
                    FullName = "Aarav Mehta",
                    Phone = "+91 98765 43210",
                    Line1 = "402, Lotus Residency, Indiranagar 12th Main",
                    City = "Bengaluru",
                    State = "Karnataka",
                    PostalCode = "560038",
                    Country = "India",
                    IsDefault = true
                }
            ]
        };

        db.Users.AddRange(adminUser, catalogUser, supportUser, customerUser);

        var catHome = new Category
        {
            Name = "Home & Living",
            Slug = "home-living",
            Icon = "home",
            Description = "Warm, tactile objects for calm everyday living.",
            ImageUrl = "https://images.unsplash.com/photo-1616486338812-3dadae4b4ace?w=800",
            Featured = true
        };
        var catKitchen = new Category
        {
            Name = "Kitchen & Dining",
            Slug = "kitchen-dining",
            Icon = "coffee",
            Description = "Stoneware, pour-over vessels, and heirloom dining.",
            ImageUrl = "https://images.unsplash.com/photo-1556910103-1c02745aae4d?w=800",
            Featured = true
        };
        var catDesk = new Category
        {
            Name = "Workspace & Desk",
            Slug = "workspace-desk",
            Icon = "briefcase",
            Description = "Thoughtful organizers, lamps, and tactile desk tools.",
            ImageUrl = "https://images.unsplash.com/photo-1593642632559-0c6d3fc62b89?w=800",
            Featured = true
        };
        db.Categories.AddRange(catHome, catKitchen, catDesk);

        var brandMora = new Brand
        {
            Name = "MORA Studio",
            Slug = "mora-studio",
            Description = "In-house minimalist essentials crafted in small batches.",
            Country = "India",
            Active = true
        };
        var brandKanso = new Brand
        {
            Name = "Kanso Craft",
            Slug = "kanso-craft",
            Description = "Japanese-inspired ceramic and woodware.",
            Country = "Japan",
            Active = true
        };
        db.Brands.AddRange(brandMora, brandKanso);

        var prod1 = new Product
        {
            Slug = "kanso-ceramic-pour-over-set",
            Name = "Kanso Ceramic Pour-Over Set",
            Brand = brandKanso,
            Category = catKitchen,
            ShortDescription = "Hand-glazed stoneware dripper and server for clean morning brews.",
            Description = "Crafted in small batches with heat-retaining stoneware, the Kanso Pour-Over Set brings ritual and precision to your daily coffee.",
            Price = 2499,
            OriginalPrice = 2999,
            DiscountPercent = 17,
            Rating = 4.8,
            ReviewCount = 1,
            Images = ["https://images.unsplash.com/photo-1514432324607-a09d9b4aefdd?w=800"],
            Sku = "MORA-KPO-01",
            Stock = 42,
            Status = ProductStatus.Active,
            Featured = true,
            IsBestSeller = true,
            IsNewArrival = false,
            Tags = ["coffee", "ceramic", "giftable"],
            Specifications =
            [
                new ProductSpecification("Material", "High-fired stoneware"),
                new ProductSpecification("Capacity", "500 ml")
            ],
            CareInstructions = "Dishwasher safe on top rack; hand wash recommended.",
            Warranty = "1 year manufacturing warranty",
            DeliveryEstimate = "3–5 business days",
            ReturnWindowDays = 15,
            TaxRatePercent = 12,
            Variants =
            [
                new ProductVariant
                {
                    Sku = "MORA-KPO-01-SND",
                    Name = "Sandstone Matte",
                    ColorName = "Sandstone",
                    ColorHex = "#D6C7B2",
                    Capacity = "500 ml",
                    Price = 2499,
                    OriginalPrice = 2999,
                    Stock = 24,
                    LowStockThreshold = 5,
                    Active = true
                },
                new ProductVariant
                {
                    Sku = "MORA-KPO-01-CHR",
                    Name = "Charcoal Glaze",
                    ColorName = "Charcoal",
                    ColorHex = "#2F3136",
                    Capacity = "500 ml",
                    Price = 2499,
                    OriginalPrice = 2999,
                    Stock = 18,
                    LowStockThreshold = 5,
                    Active = true
                }
            ]
        };

        var prod2 = new Product
        {
            Slug = "solis-walnut-desk-tray",
            Name = "Solis Walnut Desk Tray",
            Brand = brandMora,
            Category = catDesk,
            ShortDescription = "Solid steamed walnut catchall with cork-lined compartments.",
            Description = "Keep pens, keys, and daily tech organized in a single sculpted walnut tray.",
            Price = 1899,
            OriginalPrice = 2299,
            DiscountPercent = 17,
            Rating = 4.7,
            ReviewCount = 0,
            Images = ["https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=800"],
            Sku = "MORA-SDT-02",
            Stock = 30,
            Status = ProductStatus.Active,
            Featured = true,
            IsBestSeller = false,
            IsNewArrival = true,
            Tags = ["desk", "walnut", "organization"],
            Specifications =
            [
                new ProductSpecification("Material", "FSC-certified walnut & natural cork"),
                new ProductSpecification("Dimensions", "26 x 14 x 2.5 cm")
            ],
            DeliveryEstimate = "2–4 business days",
            ReturnWindowDays = 15,
            TaxRatePercent = 18,
            Variants =
            [
                new ProductVariant
                {
                    Sku = "MORA-SDT-02-WLN",
                    Name = "Natural Walnut",
                    ColorName = "Walnut",
                    ColorHex = "#6E4730",
                    Price = 1899,
                    OriginalPrice = 2299,
                    Stock = 30,
                    LowStockThreshold = 5,
                    Active = true
                }
            ]
        };

        db.Products.AddRange(prod1, prod2);

        db.Reviews.Add(new Review
        {
            Product = prod1,
            ProductName = prod1.Name,
            Customer = customerUser,
            CustomerName = customerUser.FullName,
            Rating = 5,
            Title = "Retains heat beautifully",
            Comment = "The matte sandstone glaze feels substantial and pours cleanly without dripping.",
            VerifiedPurchase = true,
            HelpfulCount = 4,
            Status = ReviewStatus.Published
        });

        db.Coupons.AddRange(
            new Coupon
            {
                Code = "MORA10",
                Description = "10% off on orders above ₹1,499",
                DiscountType = DiscountType.Percentage,
                Value = 10,
                MinOrderAmount = 1499,
                MaxDiscountAmount = 500,
                ValidFromUtc = DateTime.UtcNow.AddDays(-30),
                ValidUntilUtc = DateTime.UtcNow.AddDays(180),
                UsageLimit = 500,
                UsedCount = 12,
                Active = true
            },
            new Coupon
            {
                Code = "WELCOME250",
                Description = "Flat ₹250 off on your first order above ₹999",
                DiscountType = DiscountType.Fixed,
                Value = 250,
                MinOrderAmount = 999,
                ValidFromUtc = DateTime.UtcNow.AddDays(-30),
                ValidUntilUtc = DateTime.UtcNow.AddDays(180),
                UsageLimit = 1000,
                UsedCount = 45,
                Active = true
            }
        );

        db.Promotions.Add(new Promotion
        {
            Name = "Monsoon Home Refresh",
            Description = "15% off select Home & Living essentials.",
            DiscountType = PromotionDiscountType.Percentage,
            Value = 15,
            TargetCategory = "home-living",
            MinSpend = 1999,
            StartsAtUtc = DateTime.UtcNow.AddDays(-5),
            EndsAtUtc = DateTime.UtcNow.AddDays(45),
            Active = true
        });

        db.ShippingZones.AddRange(
            new ShippingZone
            {
                Name = "Metro Cities",
                Regions = "Bengaluru, Mumbai, Delhi NCR, Hyderabad, Chennai, Pune",
                StandardRate = 99,
                ExpressRate = 199,
                FreeShippingThreshold = 1999,
                EstimatedDays = "2–4 business days",
                Active = true
            },
            new ShippingZone
            {
                Name = "Rest of India",
                Regions = "All other serviceable pin codes",
                StandardRate = 149,
                ExpressRate = 249,
                FreeShippingThreshold = 2499,
                EstimatedDays = "4–7 business days",
                Active = true
            }
        );

        db.TaxRules.AddRange(
            new TaxRule
            {
                Name = "Ceramics & Tableware GST",
                Category = "kitchen-dining",
                HsnCode = "6911",
                RatePercent = 12,
                Inclusive = true,
                Active = true
            },
            new TaxRule
            {
                Name = "Standard Lifestyle GST",
                Category = "home-living",
                HsnCode = "4420",
                RatePercent = 18,
                Inclusive = true,
                Active = true
            }
        );

        db.HomepageContents.Add(new HomepageContent
        {
            AnnouncementText = "Complimentary shipping on orders above ₹1,999 · Use code MORA10 for 10% off",
            AnnouncementEnabled = true,
            HeroEyebrow = "Autumn / Winter Collection",
            HeroTitle = "Objects designed for slower mornings.",
            HeroSubtitle = "Tactile ceramics, solid timber deskware, and warm textiles crafted in small batches.",
            HeroCtaLabel = "Explore Collection",
            HeroCtaLink = "/catalog",
            HeroImageUrl = "https://images.unsplash.com/photo-1616486338812-3dadae4b4ace?w=1200",
            EditorialTitle = "Quiet Utility, Built to Last",
            EditorialBody = "Every MORA piece is prototyped for daily durability and honest materials."
        });

        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedExtendedCatalogAsync(
        ApplicationDbContext db,
        CancellationToken cancellationToken)
    {
        var categoriesBySlug = await db.Categories.ToDictionaryAsync(c => c.Slug, cancellationToken);
        var brandsBySlug = await db.Brands.ToDictionaryAsync(b => b.Slug, cancellationToken);

        Category EnsureCategory(string name, string slug, string icon, string desc, string img, bool featured = true)
        {
            if (categoriesBySlug.TryGetValue(slug, out var existing)) return existing;
            var cat = new Category { Name = name, Slug = slug, Icon = icon, Description = desc, ImageUrl = img, Featured = featured };
            db.Categories.Add(cat);
            categoriesBySlug[slug] = cat;
            return cat;
        }

        Brand EnsureBrand(string name, string slug, string desc, string country)
        {
            if (brandsBySlug.TryGetValue(slug, out var existing)) return existing;
            var brand = new Brand { Name = name, Slug = slug, Description = desc, Country = country, Active = true };
            db.Brands.Add(brand);
            brandsBySlug[slug] = brand;
            return brand;
        }

        var catHome = EnsureCategory("Home & Living", "home-living", "home", "Warm, tactile objects for calm everyday living.", "https://images.unsplash.com/photo-1616486338812-3dadae4b4ace?w=800");
        var catKitchen = EnsureCategory("Kitchen & Dining", "kitchen-dining", "coffee", "Stoneware, pour-over vessels, and heirloom dining.", "https://images.unsplash.com/photo-1556910103-1c02745aae4d?w=800");
        var catDesk = EnsureCategory("Workspace & Desk", "workspace-desk", "briefcase", "Thoughtful organizers, lamps, and tactile desk tools.", "https://images.unsplash.com/photo-1593642632559-0c6d3fc62b89?w=800");
        var catElectronics = EnsureCategory("Electronics & Audio", "electronics-audio", "headphones", "Acoustic speakers, desk lamps, and precision chargers.", "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=800");
        var catApparel = EnsureCategory("Apparel & Carry", "apparel-carry", "shopping-bag", "Organic cotton essentials and structured everyday totes.", "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=800");
        var catWellness = EnsureCategory("Wellness & Care", "wellness-care", "sparkles", "Botanical diffusers, linen sprays, and bath rituals.", "https://images.unsplash.com/photo-1608248597279-f99d160bfcbc?w=800");
        var catMobile = EnsureCategory("Mobile Phones", "mobile-phones", "smartphone", "Minimalist smartphones, MagSafe docks, and sleek cases.", "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=800");
        var catBeauty = EnsureCategory("Beauty & Skincare", "beauty-skincare", "sparkles", "Clean botanical serums, cleansers, and grooming kits.", "https://images.unsplash.com/photo-1596462502278-27bfdc403348?w=800");
        var catFitness = EnsureCategory("Fitness & Sports", "fitness-sports", "dumbbell", "Cork yoga mats, insulated flasks, and resistance gear.", "https://images.unsplash.com/photo-1517836357463-d25dfeac3438?w=800");
        var catBooks = EnsureCategory("Books & Stationery", "books-stationery", "book-open", "Fountain-pen notebooks, design monographs, and brass pens.", "https://images.unsplash.com/photo-1544716278-ca5e3f4abd8c?w=800");
        var catWatches = EnsureCategory("Watches & Accessories", "watches-accessories", "watch", "Sapphire-glass field watches and Italian leather straps.", "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=800");
        var catCameras = EnsureCategory("Cameras & Optics", "cameras-optics", "camera", "Compact prime lenses, travel tripods, and camera slings.", "https://images.unsplash.com/photo-1516035069371-29a1b244cc32?w=800");
        var catDisplays = EnsureCategory("Smart TV & Displays", "smart-tv-displays", "tv", "4K studio monitors, ambient lightbars, and soundbars.", "https://images.unsplash.com/photo-1593359677879-a4bb92f829d1?w=800");
        var catGaming = EnsureCategory("Gaming & Consoles", "gaming-consoles", "gamepad", "Low-latency wireless controllers and desk mats.", "https://images.unsplash.com/photo-1612287230202-1ff1d85d1bdf?w=800");

        var brandMora = EnsureBrand("MORA Studio", "mora-studio", "In-house minimalist essentials crafted in small batches.", "India");
        var brandKanso = EnsureBrand("Kanso Craft", "kanso-craft", "Japanese-inspired ceramic and woodware.", "Japan");
        var brandNordic = EnsureBrand("Nordic Form", "nordic-form", "Scandinavian lighting and architectural homewares.", "Denmark");
        var brandAura = EnsureBrand("Aura Sound", "aura-sound", "Warm-tuned wireless audio and smart desk tech.", "Germany");
        var brandTerra = EnsureBrand("Terra Loom", "terra-loom", "Handwoven organic textiles and carry goods.", "India");
        var brandVerve = EnsureBrand("Verve Mobile", "verve-mobile", "Precision mobile hardware and Qi2 charging accessories.", "Singapore");
        var brandLumina = EnsureBrand("Lumina Beauty", "lumina-beauty", "Dermatologist-tested clean skincare and serums.", "South Korea");
        var brandApex = EnsureBrand("Apex Gear", "apex-gear", "Rugged everyday carry and travel organizers.", "USA");
        var brandSolis = EnsureBrand("Solis Kitchen", "solis-kitchen", "Precision brewers, cast iron, and culinary tools.", "Switzerland");
        var brandPulse = EnsureBrand("Pulse Fit", "pulse-fit", "Ergonomic home fitness and recovery essentials.", "India");
        var brandChrono = EnsureBrand("Chrono Lab", "chrono-lab", "Minimalist mechanical and quartz timepieces.", "Japan");
        var brandOptix = EnsureBrand("Optix Pro", "optix-pro", "Creator optics, tripods, and studio lighting.", "Germany");
        var brandVertex = EnsureBrand("Vertex Tech", "vertex-tech", "High-refresh displays and USB-C hubs.", "Taiwan");
        var brandPure = EnsureBrand("Pure Botanics", "pure-botanics", "Small-batch essential oils and home fragrance.", "India");
        var brandAtelier = EnsureBrand("Atelier Paper", "atelier-paper", "Archival Japanese paper notebooks and brass pens.", "Japan");

        var existingSkus = (await db.Products.Select(p => p.Sku).ToListAsync(cancellationToken)).ToHashSet();
        var existingSlugs = (await db.Products.Select(p => p.Slug).ToListAsync(cancellationToken)).ToHashSet();

        var sampleProducts = new List<Product>
        {
            NewProduct("aura-studio-anc-headphones", "Aura Studio ANC Headphones", brandAura, catElectronics,
                "Active noise-cancelling over-ear headphones with 40-hour battery.",
                "Engineered with custom 40mm dynamic drivers, memory foam earcups, and USB-C fast charging.",
                8999, 10999, 18, 4.9, 28, "MORA-ASH-03", true, true, true,
                "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=800",
                [("MORA-ASH-03-OBS", "Obsidian Black", "#18181B", 8999, 10999, 16), ("MORA-ASH-03-SLV", "Brushed Silver", "#D4D4D8", 8999, 10999, 9)]),

            NewProduct("nordic-halo-desk-lamp", "Nordic Halo LED Desk Lamp", brandNordic, catDesk,
                "Stepless dimming architectural task lamp with warm-to-daylight spectrum.",
                "Precision-milled aluminum arm with touch dimmer and 95+ CRI eye-care LED ring.",
                4299, 4999, 14, 4.7, 19, "MORA-NHL-04", true, true, false,
                "https://images.unsplash.com/photo-1507473885765-e6ed057f782c?w=800",
                [("MORA-NHL-04-BLK", "Matte Black", "#27272A", 4299, 4999, 22), ("MORA-NHL-04-WHT", "Chalk White", "#F4F4F5", 4299, 4999, 11)]),

            NewProduct("terra-organic-canvas-tote", "Terra Organic Canvas Tote", brandTerra, catApparel,
                "Heavyweight 18oz organic cotton tote with padded 16-inch laptop sleeve.",
                "Reinforced vegetable-tanned leather handles, internal water bottle pocket, and brass key clip.",
                1999, 2499, 20, 4.6, 34, "MORA-TCT-05", true, true, true,
                "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=800",
                [("MORA-TCT-05-OLV", "Olive Moss", "#4D5D43", 1999, 2499, 35), ("MORA-TCT-05-SND", "Raw Ecru", "#E7DFD1", 1999, 2499, 20)]),

            NewProduct("kanso-matcha-whisk-bowl-kit", "Kanso Matcha Whisk & Bowl Kit", brandKanso, catKitchen,
                "Hand-thrown ceramic chawan bowl with 80-prong bamboo chasen whisk.",
                "Complete ceremonial matcha preparation set crafted for velvety micro-foam.",
                2199, 2699, 19, 4.8, 15, "MORA-KMW-06", false, true, false,
                "https://images.unsplash.com/photo-1515823064-d6e0c04616a7?w=800",
                [("MORA-KMW-06-JDE", "Jade Celadon", "#7D9B8A", 2199, 2699, 14)]),

            NewProduct("mora-linen-throw-blanket", "MORA Belgian Linen Throw", brandMora, catHome,
                "Stone-washed breathable flax linen throw for sofa or bed.",
                "Pre-washed for a relaxed drape and softened hand-feel that improves with every wash.",
                3499, 3999, 13, 4.7, 22, "MORA-MLT-07", true, false, true,
                "https://images.unsplash.com/photo-1580301762395-21ce84d00bc6?w=800",
                [("MORA-MLT-07-TER", "Terracotta", "#B4533C", 3499, 3999, 12), ("MORA-MLT-07-OAT", "Oatmeal", "#DFD7C8", 3499, 3999, 19)]),

            NewProduct("aura-mini-bluetooth-speaker", "Aura Mini Concrete Speaker", brandAura, catElectronics,
                "Compact 15W acoustic Bluetooth 5.3 speaker with weighted concrete base.",
                "Rich 360-degree room-filling sound wrapped in acoustic wool fabric.",
                3799, 4499, 16, 4.5, 41, "MORA-AMS-08", false, true, false,
                "https://images.unsplash.com/photo-1608043152269-423dbba4e7e1?w=800",
                [("MORA-AMS-08-GRY", "Concrete Grey", "#71717A", 3799, 4499, 27)]),

            NewProduct("mora-hinoki-room-diffuser", "MORA Hinoki & Cedar Diffuser", brandMora, catWellness,
                "Amber glass reed diffuser with Japanese cypress and warm cedarwood oils.",
                "Phthalate-free botanical blend that subtly scents spaces up to 12 weeks.",
                1499, 1799, 17, 4.8, 31, "MORA-MHD-09", false, true, true,
                "https://images.unsplash.com/photo-1608248597279-f99d160bfcbc?w=800",
                [("MORA-MHD-09-200", "200 ml Amber", "#92400E", 1499, 1799, 40)]),

            NewProduct("nordic-mag-wireless-pad", "Nordic MagSafe Walnut Charger", brandNordic, catElectronics,
                "15W Qi2 magnetic wireless charging pad inlaid with oiled walnut.",
                "Includes braided 1.5m USB-C cable and anti-slip weighted zinc base.",
                2299, 2799, 18, 4.6, 17, "MORA-NMC-10", false, false, true,
                "https://images.unsplash.com/photo-1586816879360-004f5b0c51e5?w=800",
                [("MORA-NMC-10-WLN", "Walnut & Slate", "#57534E", 2299, 2799, 25)]),

            NewProduct("kanso-cast-iron-kettle", "Kanso Cast Iron Gooseneck Kettle", brandKanso, catKitchen,
                "Precision-pour 800ml matte black kettle compatible with induction & gas.",
                "Balanced handle geometry for controlled, steady pour-over coffee extraction.",
                3299, 3899, 15, 4.9, 26, "MORA-KCK-11", true, true, false,
                "https://images.unsplash.com/photo-1544787219-7f47ccb76574?w=800",
                [("MORA-KCK-11-BLK", "Matte Iron", "#1C1917", 3299, 3899, 4)]),

            NewProduct("terra-merino-crew-sweater", "Terra Combed Cotton Crewneck", brandTerra, catApparel,
                "Midweight 320gsm organic cotton knit with ribbed cuffs.",
                "Breathable year-round layer knitted with zero-twist long-staple cotton.",
                2799, 3299, 15, 4.5, 11, "MORA-TCC-12", false, false, true,
                "https://images.unsplash.com/photo-1556905055-8f358a7a47b2?w=800",
                [("MORA-TCC-12-NVY", "Deep Navy (M)", "#1E3A5F", 2799, 3299, 15), ("MORA-TCC-12-SGE", "Sage (L)", "#6B7F6E", 2799, 3299, 10)]),

            NewProduct("mora-brass-pen-stand", "MORA Solid Brass Pen & Card Stand", brandMora, catDesk,
                "CNC-machined solid brass desk block with satin brushed finish.",
                "Develops a natural warm patina over time; holds 2 pens and business cards.",
                1299, 1499, 13, 4.4, 9, "MORA-MBP-13", false, false, false,
                "https://images.unsplash.com/photo-1518455027359-f3f8164ba6bd?w=800",
                [("MORA-MBP-13-BRS", "Brushed Brass", "#B48B3E", 1299, 1499, 3)]),

            NewProduct("nordic-terrazzo-planter", "Nordic Terrazzo Indoor Planter", brandNordic, catHome,
                "6-inch matte terrazzo pot with drainage hole and matching saucer.",
                "Hand-cast mineral composite suitable for monstera, pothos, or tabletop succulents.",
                1199, 1499, 20, 4.6, 14, "MORA-NTP-14", false, false, false,
                "https://images.unsplash.com/photo-1485955900006-10f4d324d411?w=800",
                [("MORA-NTP-14-SPK", "Speckled Chalk", "#E5E7EB", 1199, 1499, 28)]),

            NewProduct("mora-eucalyptus-bath-salts", "MORA Eucalyptus Magnesium Soak", brandMora, catWellness,
                "500g mineral-rich Epsom & Dead Sea salt soak with eucalyptus oil.",
                "Formulated to soothe sore muscles and promote restful evening recovery.",
                899, 1099, 18, 4.7, 21, "MORA-MEB-15", false, true, false,
                "https://images.unsplash.com/photo-1540555700478-4be289fbecef?w=800",
                [("MORA-MEB-15-500", "500 g Pouch", "#65A30D", 899, 1099, 45)]),

            NewProduct("terra-tech-organizer-pouch", "Terra Waxed Canvas Tech Kit", brandTerra, catApparel,
                "Compact clamshell organizer for chargers, SSDs, cables, and adapters.",
                "Water-resistant waxed canvas exterior with elastic mesh loops.",
                1599, 1899, 16, 4.8, 29, "MORA-TTO-16", true, true, true,
                "https://images.unsplash.com/photo-1547949003-9792a18a2601?w=800",
                [("MORA-TTO-16-CHR", "Slate Charcoal", "#3F3F46", 1599, 1899, 0)])
        };

        foreach (var prod in sampleProducts)
        {
            if (!existingSkus.Contains(prod.Sku) && !existingSlugs.Contains(prod.Slug))
            {
                db.Products.Add(prod);
                existingSkus.Add(prod.Sku);
                existingSlugs.Add(prod.Slug);
            }
        }

        // Generate 100+ additional products across all 14 categories and 15 brands for load/pagination testing
        var allCategories = new[]
        {
            catHome, catKitchen, catDesk, catElectronics, catApparel, catWellness,
            catMobile, catBeauty, catFitness, catBooks, catWatches, catCameras, catDisplays, catGaming
        };
        var allBrands = new[]
        {
            brandMora, brandKanso, brandNordic, brandAura, brandTerra,
            brandVerve, brandLumina, brandApex, brandSolis, brandPulse,
            brandChrono, brandOptix, brandVertex, brandPure, brandAtelier
        };
        var categoryAdjectives = new[] { "Studio", "Essential", "Signature", "Compact", "Pro", "Everyday", "Minimal", "Craft" };
        var categoryNouns = new Dictionary<string, string[]>
        {
            ["home-living"] = ["Linen Cushion", "Woven Throw", "Stoneware Vase", "Table Tray", "Floor Lantern", "Wool Rug", "Wall Shelf", "Oak Mirror"],
            ["kitchen-dining"] = ["Pour-Over Kettle", "Ceramic Mug", "Cast Iron Skillet", "Tea Infuser", "Bamboo Board", "Espresso Cup", "Spice Jar Set", "Carafe"],
            ["desk-workspace"] = ["Mechanical Keyboard", "Aluminum Stand", "Felt Desk Mat", "Cable Organizer", "Pen Tray", "Monitor Riser", "USB-C Dock", "Task Light"],
            ["electronics-audio"] = ["Wireless Speaker", "ANC Earbuds", "DAC Amplifier", "Braided Cable", "GaN Charger", "Studio Mic", "Soundbar Mini", "Turntable"],
            ["apparel-carry"] = ["Canvas Backpack", "Merino Crewneck", "Weekender Duffel", "Tech Sling", "Cotton Overshirt", "Passport Folio", "Laptop Sleeve", "Tote Bag"],
            ["wellness-care"] = ["Aroma Diffuser", "Cedar Room Mist", "Bath Towel Set", "Soy Candle", "Herbal Bath Salt", "Sleep Mask", "Hand Wash", "Linen Spray"],
            ["mobile-phones"] = ["Aramid Case", "MagSafe Stand", "5G Smartphone", "Power Bank 10K", "Tempered Shield", "Car Mount", "Bumper Frame", "Qi2 Pad"],
            ["beauty-skincare"] = ["Vitamin C Serum", "Hydrating Cleanser", "SPF 50 Fluid", "Niacinamide Drops", "Lip Balm Trio", "Clay Mask", "Night Cream", "Toner Mist"],
            ["fitness-sports"] = ["Cork Yoga Mat", "Insulated Flask", "Resistance Band Set", "Foam Roller", "Jump Rope", "Gym Duffel", "Kettlebell 8kg", "Grip Gloves"],
            ["books-stationery"] = ["Dot-Grid Notebook", "Solid Brass Pen", "Design Annual", "Fountain Ink", "Desk Calendar", "Sketch Pad", "Bookends Pair", "Washi Tape Set"],
            ["watches-accessories"] = ["Field Watch 38mm", "Leather Strap", "Chronograph", "Travel Watch Roll", "Titanium Buckle", "Mesh Bracelet", "Automatic Diver", "Cardholder"],
            ["cameras-optics"] = ["Carbon Tripod", "Camera Sling 6L", "ND Filter Kit", "35mm Prime Lens", "LED Pocket Light", "Memory Case", "Neck Strap", "Cleaning Kit"],
            ["smart-tv-displays"] = ["27-inch 4K Monitor", "Screen Lightbar", "Streaming Stick", "Wall Mount Arm", "OLED Display 42", "Calibration Puck", "HDMI 2.1 Cable", "Sound Deck"],
            ["gaming-consoles"] = ["Wireless Controller", "RGB Deskpad", "Hall-Effect Pad", "Headset Stand", "Charging Dock", "Handheld Case", "Pro Thumbgrips", "Capture Box"],
        };

        for (var i = 1; i <= 104; i++)
        {
            var cat = allCategories[(i - 1) % allCategories.Length];
            var brand = allBrands[(i - 1) % allBrands.Length];
            var nouns = categoryNouns.GetValueOrDefault(cat.Slug, ["Essential Item"]);
            var adj = categoryAdjectives[(i - 1) % categoryAdjectives.Length];
            var noun = nouns[((i - 1) / allCategories.Length) % nouns.Length];
            var sku = $"MORA-LD-{i:D3}";
            var slug = $"{brand.Slug}-{cat.Slug}-{i:D3}";

            if (existingSkus.Contains(sku) || existingSlugs.Contains(slug)) continue;

            var price = 799m + (i % 15) * 650m;
            var hasDiscount = i % 3 != 0;
            decimal? origPrice = hasDiscount ? Math.Round(price * 1.22m / 10m) * 10m : null;
            int? discountPct = origPrice.HasValue ? (int)Math.Round((1 - price / origPrice.Value) * 100) : null;
            var rating = Math.Round(4.1 + (i % 9) * 0.1, 1);
            var reviewCount = 8 + (i * 3) % 85;
            var stock1 = i % 17 == 0 ? 0 : i % 7 == 0 ? 3 : 8 + (i % 25);
            var stock2 = i % 17 == 0 ? 0 : i % 9 == 0 ? 2 : 5 + (i % 18);
            var variantList = new List<(string Sku, string Name, string Hex, decimal Price, decimal? OrigPrice, int Stock)>
            {
                ($"{sku}-BLK", "Obsidian", "#18181B", price, origPrice, stock1),
                ($"{sku}-SND", "Warm Sand", "#D6D3D1", price, origPrice, stock2)
            };
            if (i % 2 == 0)
            {
                variantList.Add(($"{sku}-SAG", "Sage Green", "#4D7C0F", price + 200m, origPrice.HasValue ? origPrice.Value + 200m : null, i % 11 == 0 ? 0 : 12));
            }
            if (i % 3 == 0)
            {
                variantList.Add(($"{sku}-NVY", "Deep Navy", "#1E3A8A", price + 300m, origPrice.HasValue ? origPrice.Value + 300m : null, 9));
            }

            db.Products.Add(NewProduct(
                slug,
                $"{brand.Name.Split(' ')[0]} {adj} {noun}",
                brand,
                cat,
                $"Precision-crafted {noun.ToLowerInvariant()} in {cat.Name.ToLowerInvariant()}.",
                $"Designed by {brand.Name} for daily durability and clean aesthetics. Includes 1-year warranty and GST-inclusive pricing.",
                price,
                origPrice,
                discountPct,
                rating,
                reviewCount,
                sku,
                i <= 12,
                i % 4 == 0,
                i % 5 == 0,
                cat.ImageUrl ?? "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=800",
                [.. variantList]));
            existingSkus.Add(sku);
            existingSlugs.Add(slug);
        }

        if (!await db.Coupons.AnyAsync(c => c.Code == "FESTIVE20", cancellationToken))
        {
            db.Coupons.Add(new Coupon
            {
                Code = "FESTIVE20",
                Description = "20% off on orders above ₹3,999 (up to ₹1,000)",
                DiscountType = DiscountType.Percentage,
                Value = 20,
                MinOrderAmount = 3999,
                MaxDiscountAmount = 1000,
                ValidFromUtc = DateTime.UtcNow.AddDays(-10),
                ValidUntilUtc = DateTime.UtcNow.AddDays(180),
                UsageLimit = 300,
                UsedCount = 4,
                Active = true
            });
        }

        if (!await db.SupportTickets.AnyAsync(cancellationToken))
        {
            db.SupportTickets.AddRange(
                new SupportTicket
                {
                    Name = "Sneha Iyer",
                    Email = "sneha.iyer@example.com",
                    OrderNumber = "MORA-2026-1001",
                    Subject = "Need GST invoice copy",
                    Message = "Could you please share the GST invoice PDF for my recent order?",
                    Status = SupportTicketStatus.Open
                },
                new SupportTicket
                {
                    Name = "Rohan Kapoor",
                    Email = "rohan.kapoor@example.com",
                    Subject = "Bulk corporate gifting inquiry",
                    Message = "Looking for 50 units of Kanso Ceramic Pour-Over Set for Q1 onboarding kits.",
                    Status = SupportTicketStatus.Resolved
                }
            );
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedBulkCustomersAsync(
        ApplicationDbContext db,
        IPasswordHasher passwordHasher,
        CancellationToken cancellationToken)
    {
        var existingEmails = (await db.Users.Select(u => u.Email).ToListAsync(cancellationToken))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var firstNames = new[] { "Rohan", "Priya", "Siddharth", "Neha", "Aditya", "Pooja", "Karan", "Meera", "Arjun", "Divya" };
        var lastNames = new[] { "Patil", "Deshmukh", "Kulkarni", "Joshi", "Nair", "Iyer", "Verma", "Kapoor", "Menon", "Bhat" };
        var cities = new (string City, string State, string Pin)[]
        {
            ("Kolhapur", "Maharashtra", "416114"),
            ("Pune", "Maharashtra", "411001"),
            ("Mumbai", "Maharashtra", "400001"),
            ("Bengaluru", "Karnataka", "560038"),
            ("Hyderabad", "Telangana", "500033"),
            ("New Delhi", "Delhi", "110001"),
            ("Chennai", "Tamil Nadu", "600001"),
            ("Jaipur", "Rajasthan", "302001"),
            ("Ahmedabad", "Gujarat", "380009"),
            ("Kochi", "Kerala", "682001"),
        };

        var sharedHash = passwordHasher.Hash("Customer@123");
        var currentCustomers = await db.Users.CountAsync(u => u.Role == UserRole.Customer, cancellationToken);

        for (var i = 1; i <= 55 && currentCustomers < 50; i++)
        {
            var first = firstNames[(i - 1) % firstNames.Length];
            var last = lastNames[((i - 1) / firstNames.Length) % lastNames.Length];
            var fullName = $"{first} {last}";
            var email = $"{first.ToLowerInvariant()}.{last.ToLowerInvariant()}{i:D2}@example.com";
            if (existingEmails.Contains(email)) continue;

            var loc = cities[(i - 1) % cities.Length];

            db.Users.Add(new User
            {
                FullName = fullName,
                Email = email,
                Phone = $"+91 98765 {10000 + i:D5}",
                PasswordHash = sharedHash,
                Role = UserRole.Customer,
                AvatarInitials = $"{first[0]}{last[0]}",
                EmailVerified = true,
                NewsletterOptIn = i % 2 == 0,
                OrderSmsAlerts = true,
                Addresses =
                [
                    new Address
                    {
                        Label = "Home",
                        FullName = fullName,
                        Phone = $"+91 98765 {10000 + i:D5}",
                        Line1 = $"{10 + i}, Main Market Road",
                        City = loc.City,
                        State = loc.State,
                        PostalCode = loc.Pin,
                        Country = "India",
                        IsDefault = true
                    }
                ]
            });

            existingEmails.Add(email);
            currentCustomers++;
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static Product NewProduct(
        string slug,
        string name,
        Brand brand,
        Category category,
        string shortDesc,
        string desc,
        decimal price,
        decimal? origPrice,
        int? discountPct,
        double rating,
        int reviewCount,
        string sku,
        bool featured,
        bool bestSeller,
        bool newArrival,
        string imageUrl,
        (string Sku, string Name, string Hex, decimal Price, decimal? OrigPrice, int Stock)[] variants)
    {
        var p = new Product
        {
            Slug = slug,
            Name = name,
            Brand = brand,
            Category = category,
            ShortDescription = shortDesc,
            Description = desc,
            Price = price,
            OriginalPrice = origPrice,
            DiscountPercent = discountPct,
            Rating = rating,
            ReviewCount = reviewCount,
            Images = BuildGallery(imageUrl, category.Slug),
            Sku = sku,
            Status = ProductStatus.Active,
            Featured = featured,
            IsBestSeller = bestSeller,
            IsNewArrival = newArrival,
            Tags = [category.Slug, brand.Slug],
            Specifications =
            [
                new ProductSpecification("Brand", brand.Name),
                new ProductSpecification("Category", category.Name),
                new ProductSpecification("Origin", brand.Country),
                new ProductSpecification("Warranty", "1-Year Manufacturer Warranty")
            ],
            CareInstructions = "Wipe clean with a soft dry microfiber cloth. Avoid harsh chemical solvents.",
            Warranty = "1-Year MORA Care & Replacement Warranty",
            DeliveryEstimate = "2–4 business days",
            ReturnWindowDays = 15,
            TaxRatePercent = 18,
            Variants = variants.Select(v => new ProductVariant
            {
                Sku = v.Sku,
                Name = v.Name,
                ColorName = v.Name,
                ColorHex = v.Hex,
                Price = v.Price,
                OriginalPrice = v.OrigPrice,
                Stock = v.Stock,
                LowStockThreshold = 5,
                Active = true
            }).ToList()
        };
        p.RecalculateStock();
        return p;
    }

    private static List<string> BuildGallery(string primaryImage, string categorySlug)
    {
        var extras = new[]
        {
            "https://images.unsplash.com/photo-1526170375885-4d8ecf77b99f?w=800",
            "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=800",
            "https://images.unsplash.com/photo-1491553895911-0055eca6402d?w=800",
            "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=800",
            "https://images.unsplash.com/photo-1507473885765-e6ed057f782c?w=800",
            "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=800",
        };
        var offset = Math.Abs(categorySlug.GetHashCode()) % extras.Length;
        var gallery = new List<string> { primaryImage };
        for (var i = 0; i < extras.Length && gallery.Count < 4; i++)
        {
            var candidate = extras[(offset + i) % extras.Length];
            if (!gallery.Contains(candidate))
            {
                gallery.Add(candidate);
            }
        }
        return gallery;
    }
}
