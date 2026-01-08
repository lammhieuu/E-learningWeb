namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class bay : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Khoa_hoc", "Ngay_bat_dau", c => c.DateTime(nullable: false));
            AddColumn("dbo.Khoa_hoc", "Ngay_ket_thuc", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Khoa_hoc", "Ngay_ket_thuc");
            DropColumn("dbo.Khoa_hoc", "Ngay_bat_dau");
        }
    }
}
