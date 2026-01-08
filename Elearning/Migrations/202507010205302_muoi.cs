namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class muoi : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Dethi_khoahoc",
                c => new
                    {
                        Id_dethi = c.Int(nullable: false, identity: true),
                        Ten_de_thi = c.String(),
                        Mo_ta = c.String(),
                        Thoi_gian_de_thi = c.Time(nullable: false, precision: 7),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        Id_khoahoc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id_dethi)
                .ForeignKey("dbo.Khoa_hoc", t => t.Id_khoahoc, cascadeDelete: true)
                .Index(t => t.Id_khoahoc);
            
            CreateTable(
                "dbo.Cauhoi_dethi_khoahoc",
                c => new
                    {
                        Id_cauhoi = c.Int(nullable: false, identity: true),
                        Noi_dung = c.String(nullable: false),
                        Doi_tuong = c.String(),
                        Ghi_chu = c.String(),
                        Diem = c.Int(nullable: false),
                        Loai_tra_loi = c.Int(nullable: false),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(),
                        Modifyby = c.Guid(),
                        Modify_Date = c.DateTime(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        Id_dethi = c.Int(nullable: false),
                        Cauhoi_dethi_khoahoc_Id_cauhoi = c.Int(),
                    })
                .PrimaryKey(t => t.Id_cauhoi)
                .ForeignKey("dbo.Cauhoi_dethi_khoahoc", t => t.Cauhoi_dethi_khoahoc_Id_cauhoi)
                .ForeignKey("dbo.Dethi_khoahoc", t => t.Id_dethi, cascadeDelete: true)
                .Index(t => t.Id_dethi)
                .Index(t => t.Cauhoi_dethi_khoahoc_Id_cauhoi);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Dethi_khoahoc", "Id_khoahoc", "dbo.Khoa_hoc");
            DropForeignKey("dbo.Cauhoi_dethi_khoahoc", "Id_dethi", "dbo.Dethi_khoahoc");
            DropForeignKey("dbo.Cauhoi_dethi_khoahoc", "Cauhoi_dethi_khoahoc_Id_cauhoi", "dbo.Cauhoi_dethi_khoahoc");
            DropIndex("dbo.Cauhoi_dethi_khoahoc", new[] { "Cauhoi_dethi_khoahoc_Id_cauhoi" });
            DropIndex("dbo.Cauhoi_dethi_khoahoc", new[] { "Id_dethi" });
            DropIndex("dbo.Dethi_khoahoc", new[] { "Id_khoahoc" });
            DropTable("dbo.Cauhoi_dethi_khoahoc");
            DropTable("dbo.Dethi_khoahoc");
        }
    }
}
