namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class muoi_bon : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Chitiet_baithi_khoahoc",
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
                .ForeignKey("dbo.BaiThi_KetQua_KHoaHoc", t => t.Id_BaiThi_KetQua, cascadeDelete: true)
                .ForeignKey("dbo.Cauhoi_dethi_khoahoc", t => t.Id_CauHoi, cascadeDelete: false)
                .Index(t => t.Id_BaiThi_KetQua)
                .Index(t => t.Id_CauHoi);
            
            CreateTable(
                "dbo.BaiThi_KetQua_KHoaHoc",
                c => new
                    {
                        Id_BaiThi_KetQua = c.Int(nullable: false, identity: true),
                        Id_dethi = c.Int(nullable: false),
                        User_id = c.Guid(nullable: false),
                        Diem = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Ngay_Gio_BatDau = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        Ngay_Gio_KetThuc = c.DateTime(nullable: false, precision: 7, storeType: "datetime2"),
                        IsDelete = c.Boolean(nullable: false),
                        CreateBy = c.Guid(nullable: false),
                        UpdateBy = c.Guid(nullable: false),
                        ModifyBy = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id_BaiThi_KetQua)
                .ForeignKey("dbo.Dethi_khoahoc", t => t.Id_dethi, cascadeDelete: true)
                .Index(t => t.Id_dethi);
            
            CreateTable(
                "dbo.DM_ket_qua_thi",
                c => new
                    {
                        Id_ket_qua_thi = c.Int(nullable: false, identity: true),
                        Ten_ket_qua_thi = c.String(),
                        IsDelete = c.Boolean(nullable: false),
                        CreateBy = c.Guid(nullable: false),
                        UpdateBy = c.Guid(),
                        ModifyBy = c.Guid(),
                    })
                .PrimaryKey(t => t.Id_ket_qua_thi);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Chitiet_baithi_khoahoc", "Id_CauHoi", "dbo.Cauhoi_dethi_khoahoc");
            DropForeignKey("dbo.BaiThi_KetQua_KHoaHoc", "Id_dethi", "dbo.Dethi_khoahoc");
            DropForeignKey("dbo.Chitiet_baithi_khoahoc", "Id_BaiThi_KetQua", "dbo.BaiThi_KetQua_KHoaHoc");
            DropIndex("dbo.BaiThi_KetQua_KHoaHoc", new[] { "Id_dethi" });
            DropIndex("dbo.Chitiet_baithi_khoahoc", new[] { "Id_CauHoi" });
            DropIndex("dbo.Chitiet_baithi_khoahoc", new[] { "Id_BaiThi_KetQua" });
            DropTable("dbo.DM_ket_qua_thi");
            DropTable("dbo.BaiThi_KetQua_KHoaHoc");
            DropTable("dbo.Chitiet_baithi_khoahoc");
        }
    }
}
