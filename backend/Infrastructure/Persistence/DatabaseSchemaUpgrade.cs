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

        const string enumConversionSql = """
            DO $$
            BEGIN
                IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'Users' AND column_name = 'Role' AND data_type IN ('integer', 'smallint')) THEN
                    ALTER TABLE "Users" ALTER COLUMN "Role" TYPE varchar(32) USING CASE "Role" WHEN 1 THEN 'Customer' WHEN 2 THEN 'Support' WHEN 3 THEN 'CatalogManager' WHEN 4 THEN 'Admin' ELSE 'Customer' END;
                END IF;
                IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'Users' AND column_name = 'Status' AND data_type IN ('integer', 'smallint')) THEN
                    ALTER TABLE "Users" ALTER COLUMN "Status" TYPE varchar(32) USING CASE "Status" WHEN 1 THEN 'Active' WHEN 2 THEN 'Suspended' ELSE 'Active' END;
                END IF;
                IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'RoleDefinitions' AND column_name = 'Role' AND data_type IN ('integer', 'smallint')) THEN
                    ALTER TABLE "RoleDefinitions" ALTER COLUMN "Role" TYPE varchar(32) USING CASE "Role" WHEN 1 THEN 'Customer' WHEN 2 THEN 'Support' WHEN 3 THEN 'CatalogManager' WHEN 4 THEN 'Admin' ELSE 'Customer' END;
                END IF;
                IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'Products' AND column_name = 'Status' AND data_type IN ('integer', 'smallint')) THEN
                    ALTER TABLE "Products" ALTER COLUMN "Status" TYPE varchar(32) USING CASE "Status" WHEN 1 THEN 'Active' WHEN 2 THEN 'Draft' WHEN 3 THEN 'Archived' ELSE 'Active' END;
                END IF;
                IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'InventoryAdjustments' AND column_name = 'Reason' AND data_type IN ('integer', 'smallint')) THEN
                    ALTER TABLE "InventoryAdjustments" ALTER COLUMN "Reason" TYPE varchar(32) USING CASE "Reason" WHEN 1 THEN 'Restock' WHEN 2 THEN 'Sale' WHEN 3 THEN 'Damage' WHEN 4 THEN 'Audit' WHEN 5 THEN 'Return' ELSE 'Audit' END;
                END IF;
                IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'Coupons' AND column_name = 'DiscountType' AND data_type IN ('integer', 'smallint')) THEN
                    ALTER TABLE "Coupons" ALTER COLUMN "DiscountType" TYPE varchar(32) USING CASE "DiscountType" WHEN 1 THEN 'Percentage' WHEN 2 THEN 'Fixed' ELSE 'Percentage' END;
                END IF;
                IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'Promotions' AND column_name = 'DiscountType' AND data_type IN ('integer', 'smallint')) THEN
                    ALTER TABLE "Promotions" ALTER COLUMN "DiscountType" TYPE varchar(32) USING CASE "DiscountType" WHEN 1 THEN 'Percentage' WHEN 2 THEN 'Fixed' WHEN 3 THEN 'FreeShipping' ELSE 'Percentage' END;
                END IF;
                IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'Orders' AND column_name = 'DeliveryMethod' AND data_type IN ('integer', 'smallint')) THEN
                    ALTER TABLE "Orders" ALTER COLUMN "DeliveryMethod" TYPE varchar(32) USING CASE "DeliveryMethod" WHEN 1 THEN 'Standard' WHEN 2 THEN 'Express' ELSE 'Standard' END;
                END IF;
                IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'Orders' AND column_name = 'Status' AND data_type IN ('integer', 'smallint')) THEN
                    ALTER TABLE "Orders" ALTER COLUMN "Status" TYPE varchar(32) USING CASE "Status" WHEN 1 THEN 'Placed' WHEN 2 THEN 'Confirmed' WHEN 3 THEN 'Processing' WHEN 4 THEN 'Shipped' WHEN 5 THEN 'OutForDelivery' WHEN 6 THEN 'Delivered' WHEN 7 THEN 'Cancelled' WHEN 8 THEN 'Returned' WHEN 9 THEN 'Refunded' ELSE 'Placed' END;
                END IF;
                IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'Orders' AND column_name = 'PaymentMethod' AND data_type IN ('integer', 'smallint')) THEN
                    ALTER TABLE "Orders" ALTER COLUMN "PaymentMethod" TYPE varchar(32) USING CASE "PaymentMethod" WHEN 1 THEN 'Upi' WHEN 2 THEN 'Card' WHEN 3 THEN 'Netbanking' WHEN 4 THEN 'Cod' ELSE 'Upi' END;
                END IF;
                IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'Orders' AND column_name = 'PaymentStatus' AND data_type IN ('integer', 'smallint')) THEN
                    ALTER TABLE "Orders" ALTER COLUMN "PaymentStatus" TYPE varchar(32) USING CASE "PaymentStatus" WHEN 1 THEN 'Pending' WHEN 2 THEN 'Paid' WHEN 3 THEN 'Failed' WHEN 4 THEN 'Refunded' ELSE 'Pending' END;
                END IF;
                IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'ShipmentEvents' AND column_name = 'Status' AND data_type IN ('integer', 'smallint')) THEN
                    ALTER TABLE "ShipmentEvents" ALTER COLUMN "Status" TYPE varchar(32) USING CASE "Status" WHEN 1 THEN 'Placed' WHEN 2 THEN 'Confirmed' WHEN 3 THEN 'Processing' WHEN 4 THEN 'Shipped' WHEN 5 THEN 'OutForDelivery' WHEN 6 THEN 'Delivered' WHEN 7 THEN 'Cancelled' WHEN 8 THEN 'Returned' WHEN 9 THEN 'Refunded' ELSE 'Placed' END;
                END IF;
                IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'ReturnRequests' AND column_name = 'Status' AND data_type IN ('integer', 'smallint')) THEN
                    ALTER TABLE "ReturnRequests" ALTER COLUMN "Status" TYPE varchar(32) USING CASE "Status" WHEN 1 THEN 'Requested' WHEN 2 THEN 'Approved' WHEN 3 THEN 'PickupScheduled' WHEN 4 THEN 'Received' WHEN 5 THEN 'Refunded' WHEN 6 THEN 'Rejected' ELSE 'Requested' END;
                END IF;
                IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'Reviews' AND column_name = 'Status' AND data_type IN ('integer', 'smallint')) THEN
                    ALTER TABLE "Reviews" ALTER COLUMN "Status" TYPE varchar(32) USING CASE "Status" WHEN 1 THEN 'Published' WHEN 2 THEN 'Pending' WHEN 3 THEN 'Flagged' WHEN 4 THEN 'Hidden' ELSE 'Published' END;
                END IF;
                IF EXISTS (SELECT 1 FROM information_schema.columns WHERE table_name = 'SupportTickets' AND column_name = 'Status' AND data_type IN ('integer', 'smallint')) THEN
                    ALTER TABLE "SupportTickets" ALTER COLUMN "Status" TYPE varchar(32) USING CASE "Status" WHEN 1 THEN 'Open' WHEN 2 THEN 'Resolved' ELSE 'Open' END;
                END IF;
            END $$;
            """;

        await db.Database.ExecuteSqlRawAsync(enumConversionSql, cancellationToken);
    }
}
