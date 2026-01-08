namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class hia_nam : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Bai_hoc_file", "Thoi_gian_bai_giang", c => c.Time(nullable: false, precision: 7));
            AddColumn("dbo.Ngan_hang_cau_hoi", "Id_khoahoc", c => c.Int(nullable: false));
            AddColumn("dbo.Lop_hoc", "IsFree", c => c.Boolean(nullable: false));
            AddColumn("dbo.Lop_hoc", "Price", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Lop_hoc", "Price");
            DropColumn("dbo.Lop_hoc", "IsFree");
            DropColumn("dbo.Ngan_hang_cau_hoi", "Id_khoahoc");
            DropColumn("dbo.Bai_hoc_file", "Thoi_gian_bai_giang");
        }
    }
}
