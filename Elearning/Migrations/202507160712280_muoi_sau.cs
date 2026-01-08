namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class muoi_sau : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Dethi_baihoc",
                c => new
                    {
                        Id_dethi = c.Int(nullable: false, identity: true),
                        Ten_de_thi = c.String(nullable: false, maxLength: 200),
                        Mo_ta = c.String(maxLength: 500),
                        Thoi_gian_de_thi = c.Time(nullable: false, precision: 7),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(),
                        Modifyby = c.Guid(),
                        Modify_Date = c.DateTime(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        Id_baihoc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id_dethi)
                .ForeignKey("dbo.Bai_hoc", t => t.Id_baihoc, cascadeDelete: true)
                .Index(t => t.Id_baihoc);
            
            CreateTable(
                "dbo.Cauhoi_dethi_baihoc",
                c => new
                    {
                        Id_cauhoi = c.Int(nullable: false, identity: true),
                        Noi_dung = c.String(nullable: false),
                        Doi_tuong = c.String(),
                        Ghi_chu = c.String(),
                        Do_kho_cau_hoi = c.Int(nullable: false),
                        Diem = c.Int(nullable: false),
                        Loai_tra_loi = c.Int(nullable: false),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(),
                        Modifyby = c.Guid(),
                        Modify_Date = c.DateTime(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        Id_dethi = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id_cauhoi)
                .ForeignKey("dbo.Dethi_baihoc", t => t.Id_dethi, cascadeDelete: true)
                .Index(t => t.Id_dethi);
            
            CreateTable(
                "dbo.Chitiet_baithi_baihoc",
                c => new
                    {
                        Id_ChiTiet = c.Int(nullable: false, identity: true),
                        Id_BaiThi_KetQua = c.Int(nullable: false),
                        Id_CauHoi = c.Int(nullable: false),
                        Id_DapAn_Chon = c.Int(nullable: false),
                        Diem_CauHoi = c.Decimal(nullable: false, precision: 18, scale: 2),
                        IsCorrect = c.Boolean(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        CreateBy = c.Guid(nullable: false),
                        UpdateBy = c.Guid(nullable: false),
                        ModifyBy = c.Guid(nullable: false),
                        User_id = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id_ChiTiet)
                .ForeignKey("dbo.BaiThi_KetQua_BaiHoc", t => t.Id_BaiThi_KetQua, cascadeDelete: true)
                .ForeignKey("dbo.Cauhoi_dethi_baihoc", t => t.Id_CauHoi, cascadeDelete: false)
                .Index(t => t.Id_BaiThi_KetQua)
                .Index(t => t.Id_CauHoi);
            
            CreateTable(
                "dbo.BaiThi_KetQua_BaiHoc",
                c => new
                    {
                        Id_BaiThi_KetQua = c.Int(nullable: false, identity: true),
                        Id_dethi = c.Int(nullable: false),
                        User_id = c.Guid(nullable: false),
                        Diem = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Ngay_Gio_BatDau = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        Ngay_Gio_KetThuc = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        Id_ketquathi = c.Int(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        CreateBy = c.Guid(nullable: false),
                        UpdateBy = c.Guid(nullable: false),
                        ModifyBy = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id_BaiThi_KetQua)
                .ForeignKey("dbo.Dethi_khoahoc", t => t.Id_dethi, cascadeDelete: true)
                .Index(t => t.Id_dethi);
            
            CreateTable(
                "dbo.Mien_Kien_thuc_cauhoi_dethi_baihoc",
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
                .ForeignKey("dbo.Cauhoi_dethi_baihoc", t => t.Id_cauhoi, cascadeDelete: true)
                .ForeignKey("dbo.Mien_kien_thuc", t => t.Id_mien_kien_thuc, cascadeDelete: false)
                .Index(t => t.Id_cauhoi)
                .Index(t => t.Id_mien_kien_thuc);
            
            CreateTable(
                "dbo.Dapan_dethi_baihoc",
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
                .ForeignKey("dbo.Cauhoi_dethi_baihoc", t => t.Id_cauhoi, cascadeDelete: true)
                .Index(t => t.Id_cauhoi);
            
            AddColumn("dbo.BaiThi_KetQua_KHoaHoc", "Id_ket_qua_thi", c => c.Int(nullable: false));
            AddColumn("dbo.Luat_Dethi_khoahoc", "KetQuaDat", c => c.Double(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Cauhoi_dethi_baihoc", "Id_dethi", "dbo.Dethi_baihoc");
            DropForeignKey("dbo.Dapan_dethi_baihoc", "Id_cauhoi", "dbo.Cauhoi_dethi_baihoc");
            DropForeignKey("dbo.Chitiet_baithi_baihoc", "Id_CauHoi", "dbo.Cauhoi_dethi_baihoc");
            DropForeignKey("dbo.BaiThi_KetQua_BaiHoc", "Id_dethi", "dbo.Dethi_khoahoc");
            DropForeignKey("dbo.Mien_Kien_thuc_cauhoi_dethi_baihoc", "Id_mien_kien_thuc", "dbo.Mien_kien_thuc");
            DropForeignKey("dbo.Mien_Kien_thuc_cauhoi_dethi_baihoc", "Id_cauhoi", "dbo.Cauhoi_dethi_baihoc");
            DropForeignKey("dbo.Chitiet_baithi_baihoc", "Id_BaiThi_KetQua", "dbo.BaiThi_KetQua_BaiHoc");
            DropForeignKey("dbo.Dethi_baihoc", "Id_baihoc", "dbo.Bai_hoc");
            DropIndex("dbo.Dapan_dethi_baihoc", new[] { "Id_cauhoi" });
            DropIndex("dbo.Mien_Kien_thuc_cauhoi_dethi_baihoc", new[] { "Id_mien_kien_thuc" });
            DropIndex("dbo.Mien_Kien_thuc_cauhoi_dethi_baihoc", new[] { "Id_cauhoi" });
            DropIndex("dbo.BaiThi_KetQua_BaiHoc", new[] { "Id_dethi" });
            DropIndex("dbo.Chitiet_baithi_baihoc", new[] { "Id_CauHoi" });
            DropIndex("dbo.Chitiet_baithi_baihoc", new[] { "Id_BaiThi_KetQua" });
            DropIndex("dbo.Cauhoi_dethi_baihoc", new[] { "Id_dethi" });
            DropIndex("dbo.Dethi_baihoc", new[] { "Id_baihoc" });
            DropColumn("dbo.Luat_Dethi_khoahoc", "KetQuaDat");
            DropColumn("dbo.BaiThi_KetQua_KHoaHoc", "Id_ket_qua_thi");
            DropTable("dbo.Dapan_dethi_baihoc");
            DropTable("dbo.Mien_Kien_thuc_cauhoi_dethi_baihoc");
            DropTable("dbo.BaiThi_KetQua_BaiHoc");
            DropTable("dbo.Chitiet_baithi_baihoc");
            DropTable("dbo.Cauhoi_dethi_baihoc");
            DropTable("dbo.Dethi_baihoc");
        }
    }
}
