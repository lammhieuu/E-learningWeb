namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ba_muoi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Dethi_baihoc", "Dieu_kien_thi", c => c.Int(nullable: false));
            AddColumn("dbo.Dethi_khoahoc", "Dieu_kien_thi", c => c.Int(nullable: false));
            DropColumn("dbo.Khoa_hoc", "Dieu_kien_thi");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Khoa_hoc", "Dieu_kien_thi", c => c.Int(nullable: false));
            DropColumn("dbo.Dethi_khoahoc", "Dieu_kien_thi");
            DropColumn("dbo.Dethi_baihoc", "Dieu_kien_thi");
        }
    }
}
