namespace QLQuanCafe.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateInvoiceItemIdentity : DbMigration
    {
        public override void Up()
        {
            DropPrimaryKey("dbo.InvoiceItems");
            AlterColumn("dbo.InvoiceItems", "invoiceItemId", c => c.Int(nullable: false, identity: true));
            AddPrimaryKey("dbo.InvoiceItems", "invoiceItemId");
        }
        
        public override void Down()
        {
            DropPrimaryKey("dbo.InvoiceItems");
            AlterColumn("dbo.InvoiceItems", "invoiceItemId", c => c.Int(nullable: false));
            AddPrimaryKey("dbo.InvoiceItems", "invoiceItemId");
        }
    }
}
