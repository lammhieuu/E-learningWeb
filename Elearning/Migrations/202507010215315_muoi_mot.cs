namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class muoi_mot : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Cauhoi_dethi_khoahoc", "Cauhoi_dethi_khoahoc_Id_cauhoi", "dbo.Cauhoi_dethi_khoahoc");
            DropIndex("dbo.Cauhoi_dethi_khoahoc", new[] { "Cauhoi_dethi_khoahoc_Id_cauhoi" });
            CreateTable(
                "dbo.Dapan_dethi_khoahoc",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Thu_tu_dap_an = c.Int(nullable: false),
                        Noi_dung = c.String(),
                        La_dap_an = c.Boolean(nullable: false),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        Modify_Date = c.DateTime(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        UserID = c.Guid(nullable: false),
                        Id_cauhoi = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Cauhoi_dethi_khoahoc", t => t.Id_cauhoi, cascadeDelete: true)
                .Index(t => t.Id_cauhoi);
            
            DropColumn("dbo.Cauhoi_dethi_khoahoc", "Cauhoi_dethi_khoahoc_Id_cauhoi");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Cauhoi_dethi_khoahoc", "Cauhoi_dethi_khoahoc_Id_cauhoi", c => c.Int());
            DropForeignKey("dbo.Dapan_dethi_khoahoc", "Id_cauhoi", "dbo.Cauhoi_dethi_khoahoc");
            DropIndex("dbo.Dapan_dethi_khoahoc", new[] { "Id_cauhoi" });
            DropTable("dbo.Dapan_dethi_khoahoc");
            CreateIndex("dbo.Cauhoi_dethi_khoahoc", "Cauhoi_dethi_khoahoc_Id_cauhoi");
            AddForeignKey("dbo.Cauhoi_dethi_khoahoc", "Cauhoi_dethi_khoahoc_Id_cauhoi", "dbo.Cauhoi_dethi_khoahoc", "Id_cauhoi");
        }
    }
}
