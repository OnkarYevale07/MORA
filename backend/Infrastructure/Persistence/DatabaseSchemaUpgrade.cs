using Microsoft.EntityFrameworkCore;

namespace Mora.Infrastructure.Persistence;

/// <summary>
/// Applies idempotent DDL upgrades for existing PostgreSQL databases when
/// new columns or indexes are added after initial EnsureCreatedAsync().
/// </summary>
public static class DatabaseSchemaUpgrade
{
    public static async Task EnsureUpToDateAsync(ApplicationDbContext db, CancellationToken cancellationToken = default)
    {
        if (!db.Database.IsNpgsql())
        {
            return;
        }

        const string sql = """
            ALTER TABLE "ProductVariants"
                ADD COLUMN IF NOT EXISTS "ConcurrencyStamp" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

            ALTER TABLE "Coupons"
                ADD COLUMN IF NOT EXISTS "ConcurrencyStamp" uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

            CREATE INDEX IF NOT EXISTS "IX_Users_Role_Status" ON "Users" ("Role", "Status");
            CREATE INDEX IF NOT EXISTS "IX_RefreshTokens_UserId" ON "RefreshTokens" ("UserId");
            CREATE INDEX IF NOT EXISTS "IX_RefreshTokens_ExpiresAtUtc" ON "RefreshTokens" ("ExpiresAtUtc");
            CREATE INDEX IF NOT EXISTS "IX_Addresses_UserId_IsDefault" ON "Addresses" ("UserId", "IsDefault");
            CREATE INDEX IF NOT EXISTS "IX_Categories_ParentId" ON "Categories" ("ParentId");
            CREATE INDEX IF NOT EXISTS "IX_Categories_Featured" ON "Categories" ("Featured");
            CREATE INDEX IF NOT EXISTS "IX_Brands_Active" ON "Brands" ("Active");
            CREATE INDEX IF NOT EXISTS "IX_Products_CategoryId" ON "Products" ("CategoryId");
            CREATE INDEX IF NOT EXISTS "IX_Products_BrandId" ON "Products" ("BrandId");
            CREATE INDEX IF NOT EXISTS "IX_Products_Status_Featured_ReviewCount" ON "Products" ("Status", "Featured", "ReviewCount");
            CREATE INDEX IF NOT EXISTS "IX_Products_Status_CategoryId_Price" ON "Products" ("Status", "CategoryId", "Price");
            CREATE INDEX IF NOT EXISTS "IX_Products_Status_CreatedAt" ON "Products" ("Status", "CreatedAt");
            CREATE INDEX IF NOT EXISTS "IX_ProductVariants_ProductId_Active" ON "ProductVariants" ("ProductId", "Active");
            CREATE INDEX IF NOT EXISTS "IX_Coupons_Active_ValidUntilUtc" ON "Coupons" ("Active", "ValidUntilUtc");
            CREATE INDEX IF NOT EXISTS "IX_Promotions_Active_StartsAtUtc_EndsAtUtc" ON "Promotions" ("Active", "StartsAtUtc", "EndsAtUtc");
            CREATE INDEX IF NOT EXISTS "IX_Orders_CustomerId_CreatedAt" ON "Orders" ("CustomerId", "CreatedAt");
            CREATE INDEX IF NOT EXISTS "IX_Orders_Status" ON "Orders" ("Status");
            CREATE INDEX IF NOT EXISTS "IX_Orders_CreatedAt" ON "Orders" ("CreatedAt");
            CREATE INDEX IF NOT EXISTS "IX_OrderItems_OrderId" ON "OrderItems" ("OrderId");
            CREATE INDEX IF NOT EXISTS "IX_OrderItems_ProductId" ON "OrderItems" ("ProductId");
            CREATE INDEX IF NOT EXISTS "IX_OrderItems_VariantId" ON "OrderItems" ("VariantId");
            CREATE INDEX IF NOT EXISTS "IX_ReturnRequests_OrderId" ON "ReturnRequests" ("OrderId");
            CREATE INDEX IF NOT EXISTS "IX_ReturnRequests_CustomerId_CreatedAt" ON "ReturnRequests" ("CustomerId", "CreatedAt");
            CREATE INDEX IF NOT EXISTS "IX_ReturnRequests_Status" ON "ReturnRequests" ("Status");
            CREATE INDEX IF NOT EXISTS "IX_Reviews_ProductId_Status_CreatedAt" ON "Reviews" ("ProductId", "Status", "CreatedAt");
            CREATE INDEX IF NOT EXISTS "IX_Reviews_CustomerId" ON "Reviews" ("CustomerId");
            CREATE INDEX IF NOT EXISTS "IX_TaxRules_HsnCode_Active" ON "TaxRules" ("HsnCode", "Active");
            CREATE INDEX IF NOT EXISTS "IX_InventoryAdjustments_ProductId_VariantId_CreatedAt" ON "InventoryAdjustments" ("ProductId", "VariantId", "CreatedAt");
            CREATE INDEX IF NOT EXISTS "IX_InventoryAdjustments_CreatedAt" ON "InventoryAdjustments" ("CreatedAt");
            CREATE INDEX IF NOT EXISTS "IX_ShipmentEvents_OrderId_TimestampUtc" ON "ShipmentEvents" ("OrderId", "TimestampUtc");
            CREATE INDEX IF NOT EXISTS "IX_SupportTickets_Status_CreatedAt" ON "SupportTickets" ("Status", "CreatedAt");
            """;

        await db.Database.ExecuteSqlRawAsync(sql, cancellationToken);
    }
}
