namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class hai_chin : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Cau_hoi_khoa_hoc", "Id_khoahoc", "dbo.Khoa_hoc");
            DropForeignKey("dbo.Cau_hoi_bai_hoc", "Id_baihoc", "dbo.Bai_hoc");
            DropForeignKey("dbo.Dap_an_cau_hoi_bai_hoc", "Id_cau_hoi_bh", "dbo.Cau_hoi_bai_hoc");
            DropForeignKey("dbo.Dap_an_cau_hoi", "Id_cauhoi", "dbo.Cau_hoi_khoa_hoc");
            DropIndex("dbo.Cau_hoi_khoa_hoc", new[] { "Id_khoahoc" });
            DropIndex("dbo.Cau_hoi_bai_hoc", new[] { "Id_baihoc" });
            DropIndex("dbo.Dap_an_cau_hoi_bai_hoc", new[] { "Id_cau_hoi_bh" });
            DropIndex("dbo.Dap_an_cau_hoi", new[] { "Id_cauhoi" });
            DropTable("dbo.Cau_hoi_khoa_hoc");
            DropTable("dbo.Cau_hoi_bai_hoc");
            DropTable("dbo.Dap_an_cau_hoi_bai_hoc");
            DropTable("dbo.Dap_an_cau_hoi");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.Dap_an_cau_hoi",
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
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Dap_an_cau_hoi_bai_hoc",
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
                        Id_cau_hoi_bh = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Cau_hoi_bai_hoc",
                c => new
                    {
                        Id_cau_hoi_bh = c.Int(nullable: false, identity: true),
                        Noi_dung = c.String(),
                        Doi_tuong = c.String(),
                        Ghi_chu = c.String(),
                        Diem = c.Int(nullable: false),
                        Loai_tra_loi = c.String(),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        Modify_Date = c.DateTime(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        UserID = c.Guid(nullable: false),
                        Id_baihoc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id_cau_hoi_bh);
            
            CreateTable(
                "dbo.Cau_hoi_khoa_hoc",
                c => new
                    {
                        Id_cauhoi = c.Int(nullable: false, identity: true),
                        Noi_dung = c.String(),
                        Doi_tuong = c.String(),
                        Ghi_chu = c.String(),
                        Diem = c.Int(nullable: false),
                        Loai_tra_loi = c.String(),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        Modify_Date = c.DateTime(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        UserID = c.Guid(nullable: false),
                        Id_khoahoc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id_cauhoi);
            
            CreateIndex("dbo.Dap_an_cau_hoi", "Id_cauhoi");
            CreateIndex("dbo.Dap_an_cau_hoi_bai_hoc", "Id_cau_hoi_bh");
            CreateIndex("dbo.Cau_hoi_bai_hoc", "Id_baihoc");
            CreateIndex("dbo.Cau_hoi_khoa_hoc", "Id_khoahoc");
            AddForeignKey("dbo.Dap_an_cau_hoi", "Id_cauhoi", "dbo.Cau_hoi_khoa_hoc", "Id_cauhoi", cascadeDelete: true);
            AddForeignKey("dbo.Dap_an_cau_hoi_bai_hoc", "Id_cau_hoi_bh", "dbo.Cau_hoi_bai_hoc", "Id_cau_hoi_bh", cascadeDelete: true);
            AddForeignKey("dbo.Cau_hoi_bai_hoc", "Id_baihoc", "dbo.Bai_hoc", "Id_baihoc", cascadeDelete: true);
            AddForeignKey("dbo.Cau_hoi_khoa_hoc", "Id_khoahoc", "dbo.Khoa_hoc", "Id_khoahoc", cascadeDelete: true);
        }
    }
}
