namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class chin : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Ngan_hang_cau_hoi", "Ngan_hang_cau_hoi_Id_cauhoi", "dbo.Ngan_hang_cau_hoi");
            DropIndex("dbo.Ngan_hang_cau_hoi", new[] { "Ngan_hang_cau_hoi_Id_cauhoi" });
            DropColumn("dbo.Ngan_hang_cau_hoi", "Ngan_hang_cau_hoi_Id_cauhoi");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Ngan_hang_cau_hoi", "Ngan_hang_cau_hoi_Id_cauhoi", c => c.Int());
            CreateIndex("dbo.Ngan_hang_cau_hoi", "Ngan_hang_cau_hoi_Id_cauhoi");
            AddForeignKey("dbo.Ngan_hang_cau_hoi", "Ngan_hang_cau_hoi_Id_cauhoi", "dbo.Ngan_hang_cau_hoi", "Id_cauhoi");
        }
    }
}
