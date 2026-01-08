namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ba_bay : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Dethi_khoahoc", "Active", c => c.Boolean(nullable: false));
            AddColumn("dbo.Khoa_hoc", "Anh_bia", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Khoa_hoc", "Anh_bia");
            DropColumn("dbo.Dethi_khoahoc", "Active");
        }
    }
}
