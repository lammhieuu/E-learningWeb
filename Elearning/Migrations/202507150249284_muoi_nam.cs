namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class muoi_nam : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Mien_Kien_thuc_cauhoi_dethi_khoahoc",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Id_cauhoi = c.Int(nullable: false),
                        Id_mien_kien_thuc = c.Int(nullable: false),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        CreateDate = c.DateTime(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Cauhoi_dethi_khoahoc", t => t.Id_cauhoi, cascadeDelete: true)
                .ForeignKey("dbo.Mien_kien_thuc", t => t.Id_mien_kien_thuc, cascadeDelete: true)
                .Index(t => t.Id_cauhoi)
                .Index(t => t.Id_mien_kien_thuc);
            
            CreateTable(
                "dbo.Mien_Kien_thuc_cau_hoi",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Id_cauhoi = c.Int(nullable: false),
                        Id_mien_kien_thuc = c.Int(nullable: false),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        CreateDate = c.DateTime(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Cau_hoi_khoa_hoc", t => t.Id_cauhoi, cascadeDelete: true)
                .ForeignKey("dbo.Mien_kien_thuc", t => t.Id_mien_kien_thuc, cascadeDelete: true)
                .ForeignKey("dbo.Ngan_hang_cau_hoi", t => t.Id_cauhoi, cascadeDelete: true)
                .Index(t => t.Id_cauhoi)
                .Index(t => t.Id_mien_kien_thuc);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Mien_Kien_thuc_cau_hoi", "Id_cauhoi", "dbo.Ngan_hang_cau_hoi");
            DropForeignKey("dbo.Mien_Kien_thuc_cau_hoi", "Id_mien_kien_thuc", "dbo.Mien_kien_thuc");
            DropForeignKey("dbo.Mien_Kien_thuc_cau_hoi", "Id_cauhoi", "dbo.Cau_hoi_khoa_hoc");
            DropForeignKey("dbo.Mien_Kien_thuc_cauhoi_dethi_khoahoc", "Id_mien_kien_thuc", "dbo.Mien_kien_thuc");
            DropForeignKey("dbo.Mien_Kien_thuc_cauhoi_dethi_khoahoc", "Id_cauhoi", "dbo.Cauhoi_dethi_khoahoc");
            DropIndex("dbo.Mien_Kien_thuc_cau_hoi", new[] { "Id_mien_kien_thuc" });
            DropIndex("dbo.Mien_Kien_thuc_cau_hoi", new[] { "Id_cauhoi" });
            DropIndex("dbo.Mien_Kien_thuc_cauhoi_dethi_khoahoc", new[] { "Id_mien_kien_thuc" });
            DropIndex("dbo.Mien_Kien_thuc_cauhoi_dethi_khoahoc", new[] { "Id_cauhoi" });
            DropTable("dbo.Mien_Kien_thuc_cau_hoi");
            DropTable("dbo.Mien_Kien_thuc_cauhoi_dethi_khoahoc");
        }
    }
}
