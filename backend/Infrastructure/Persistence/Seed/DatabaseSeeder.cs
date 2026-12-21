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
        if (await db.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        logger.LogInformation("Seeding MORA initial database data...");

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
        logger.LogInformation("MORA initial database data seeded successfully.");
    }
}
