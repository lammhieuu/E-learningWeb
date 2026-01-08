namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class muoi_hai : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Cauhoi_dethi_khoahoc", "Do_kho_cau_hoi", c => c.Int(nullable: false));
            AddColumn("dbo.Ngan_hang_cau_hoi", "Do_kho_cau_hoi", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Ngan_hang_cau_hoi", "Do_kho_cau_hoi");
            DropColumn("dbo.Cauhoi_dethi_khoahoc", "Do_kho_cau_hoi");
        }
    }
}
