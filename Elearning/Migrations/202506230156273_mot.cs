namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class mot : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Bai_hoc_file",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten_file = c.String(),
                        Loai_file = c.String(),
                        File_path = c.String(),
                        File_size = c.Long(nullable: false),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        Modify_Date = c.DateTime(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        UserID = c.Guid(nullable: false),
                        Id_baihoc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Bai_hoc", t => t.Id_baihoc, cascadeDelete: true)
                .Index(t => t.Id_baihoc);
            
            CreateTable(
                "dbo.Bai_hoc",
                c => new
                    {
                        Id_baihoc = c.Int(nullable: false, identity: true),
                        Stt = c.Int(nullable: false),
                        Ten_bai_hoc = c.String(),
                        Mo_ta = c.String(),
                        Thoi_gian_bai_Hoc = c.String(),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        Modify_Date = c.DateTime(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        UserID = c.Guid(nullable: false),
                        Id_khoahoc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id_baihoc)
                .ForeignKey("dbo.Khoa_hoc", t => t.Id_khoahoc, cascadeDelete: true)
                .Index(t => t.Id_khoahoc);
            
            CreateTable(
                "dbo.Khoa_hoc",
                c => new
                    {
                        Id_khoahoc = c.Int(nullable: false, identity: true),
                        Mo_ta = c.String(),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        Modify_Date = c.DateTime(nullable: false),
                        Status = c.Boolean(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        UserID = c.Guid(nullable: false),
                        Id_lophoc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id_khoahoc)
                .ForeignKey("dbo.Lop_hoc", t => t.Id_lophoc, cascadeDelete: true)
                .Index(t => t.Id_lophoc);
            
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
                .PrimaryKey(t => t.Id_cauhoi)
                .ForeignKey("dbo.Khoa_hoc", t => t.Id_khoahoc, cascadeDelete: true)
                .Index(t => t.Id_khoahoc);
            
            CreateTable(
                "dbo.Chi_tiet_khoa_hoc",
                c => new
                    {
                        Id_khoahoc = c.Int(nullable: false),
                        Thoi_gian_khoa_hoc = c.String(),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        Modify_Date = c.DateTime(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        UserID = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id_khoahoc)
                .ForeignKey("dbo.Khoa_hoc", t => t.Id_khoahoc)
                .Index(t => t.Id_khoahoc);
            
            CreateTable(
                "dbo.Khoa_hoc_file",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Ten_file = c.String(),
                        Loai_file = c.String(),
                        File_path = c.String(),
                        File_size = c.Long(nullable: false),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        Modify_Date = c.DateTime(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        UserID = c.Guid(nullable: false),
                        Id_khoahoc = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Khoa_hoc", t => t.Id_khoahoc, cascadeDelete: true)
                .Index(t => t.Id_khoahoc);
            
            CreateTable(
                "dbo.Lop_hoc",
                c => new
                    {
                        Id_lophoc = c.Int(nullable: false, identity: true),
                        Ten_lop = c.String(),
                        Mo_ta = c.String(),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        Modify_Date = c.DateTime(nullable: false),
                        Status = c.Boolean(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        UserID = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id_lophoc);
            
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
                .PrimaryKey(t => t.Id_cau_hoi_bh)
                .ForeignKey("dbo.Bai_hoc", t => t.Id_baihoc, cascadeDelete: true)
                .Index(t => t.Id_baihoc);
            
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
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Cau_hoi_bai_hoc", t => t.Id_cau_hoi_bh, cascadeDelete: true)
                .Index(t => t.Id_cau_hoi_bh);
            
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
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Cau_hoi_khoa_hoc", t => t.Id_cauhoi, cascadeDelete: true)
                .Index(t => t.Id_cauhoi);
            
            CreateTable(
                "dbo.AspNetRoles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.AspNetUsers",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.Dap_an_cau_hoi", "Id_cauhoi", "dbo.Cau_hoi_khoa_hoc");
            DropForeignKey("dbo.Dap_an_cau_hoi_bai_hoc", "Id_cau_hoi_bh", "dbo.Cau_hoi_bai_hoc");
            DropForeignKey("dbo.Cau_hoi_bai_hoc", "Id_baihoc", "dbo.Bai_hoc");
            DropForeignKey("dbo.Bai_hoc_file", "Id_baihoc", "dbo.Bai_hoc");
            DropForeignKey("dbo.Bai_hoc", "Id_khoahoc", "dbo.Khoa_hoc");
            DropForeignKey("dbo.Khoa_hoc", "Id_lophoc", "dbo.Lop_hoc");
            DropForeignKey("dbo.Khoa_hoc_file", "Id_khoahoc", "dbo.Khoa_hoc");
            DropForeignKey("dbo.Chi_tiet_khoa_hoc", "Id_khoahoc", "dbo.Khoa_hoc");
            DropForeignKey("dbo.Cau_hoi_khoa_hoc", "Id_khoahoc", "dbo.Khoa_hoc");
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.Dap_an_cau_hoi", new[] { "Id_cauhoi" });
            DropIndex("dbo.Dap_an_cau_hoi_bai_hoc", new[] { "Id_cau_hoi_bh" });
            DropIndex("dbo.Cau_hoi_bai_hoc", new[] { "Id_baihoc" });
            DropIndex("dbo.Khoa_hoc_file", new[] { "Id_khoahoc" });
            DropIndex("dbo.Chi_tiet_khoa_hoc", new[] { "Id_khoahoc" });
            DropIndex("dbo.Cau_hoi_khoa_hoc", new[] { "Id_khoahoc" });
            DropIndex("dbo.Khoa_hoc", new[] { "Id_lophoc" });
            DropIndex("dbo.Bai_hoc", new[] { "Id_khoahoc" });
            DropIndex("dbo.Bai_hoc_file", new[] { "Id_baihoc" });
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.Dap_an_cau_hoi");
            DropTable("dbo.Dap_an_cau_hoi_bai_hoc");
            DropTable("dbo.Cau_hoi_bai_hoc");
            DropTable("dbo.Lop_hoc");
            DropTable("dbo.Khoa_hoc_file");
            DropTable("dbo.Chi_tiet_khoa_hoc");
            DropTable("dbo.Cau_hoi_khoa_hoc");
            DropTable("dbo.Khoa_hoc");
            DropTable("dbo.Bai_hoc");
            DropTable("dbo.Bai_hoc_file");
        }
    }
}
