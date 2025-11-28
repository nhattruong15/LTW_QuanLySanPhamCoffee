namespace QLQuanCafe.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Categories",
                c => new
                    {
                        categoryId = c.Int(nullable: false, identity: true),
                        categoryName = c.String(nullable: false, maxLength: 150),
                        categoryDescription = c.String(nullable: false, maxLength: 1000),
                        categoryImage = c.String(),
                    })
                .PrimaryKey(t => t.categoryId);
            
            CreateTable(
                "dbo.Products",
                c => new
                    {
                        productId = c.Int(nullable: false, identity: true),
                        productName = c.String(nullable: false, maxLength: 150),
                        productDescription = c.String(nullable: false, maxLength: 1000),
                        price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        quantity = c.Int(nullable: false),
                        status = c.String(),
                        inStock = c.Int(nullable: false),
                        image = c.String(),
                        categoryId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.productId)
                .ForeignKey("dbo.Categories", t => t.categoryId, cascadeDelete: true)
                .Index(t => t.categoryId);
            
            CreateTable(
                "dbo.InvoiceItems",
                c => new
                    {
                        invoiceItemId = c.Int(nullable: false),
                        invoiceId = c.Int(nullable: false),
                        productId = c.Int(nullable: false),
                        quantity = c.Int(nullable: false),
                        price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        notes = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.invoiceItemId)
                .ForeignKey("dbo.Invoices", t => t.invoiceId, cascadeDelete: true)
                .ForeignKey("dbo.Products", t => t.productId, cascadeDelete: true)
                .Index(t => t.invoiceId)
                .Index(t => t.productId);
            
            CreateTable(
                "dbo.Invoices",
                c => new
                    {
                        invoiceId = c.Int(nullable: false, identity: true),
                        invoiceDate = c.DateTime(nullable: false),
                        subtotal = c.Decimal(nullable: false, precision: 18, scale: 2),
                        discount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        totalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        customerId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.invoiceId)
                .ForeignKey("dbo.Customers", t => t.customerId, cascadeDelete: true)
                .Index(t => t.customerId);
            
            CreateTable(
                "dbo.Customers",
                c => new
                    {
                        customerId = c.Int(nullable: false, identity: true),
                        customerName = c.String(nullable: false),
                        customerPhone = c.String(maxLength: 50),
                        customerEmail = c.String(maxLength: 50),
                        address = c.String(maxLength: 200),
                    })
                .PrimaryKey(t => t.customerId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.InvoiceItems", "productId", "dbo.Products");
            DropForeignKey("dbo.InvoiceItems", "invoiceId", "dbo.Invoices");
            DropForeignKey("dbo.Invoices", "customerId", "dbo.Customers");
            DropForeignKey("dbo.Products", "categoryId", "dbo.Categories");
            DropIndex("dbo.Invoices", new[] { "customerId" });
            DropIndex("dbo.InvoiceItems", new[] { "productId" });
            DropIndex("dbo.InvoiceItems", new[] { "invoiceId" });
            DropIndex("dbo.Products", new[] { "categoryId" });
            DropTable("dbo.Customers");
            DropTable("dbo.Invoices");
            DropTable("dbo.InvoiceItems");
            DropTable("dbo.Products");
            DropTable("dbo.Categories");
        }
    }
}
