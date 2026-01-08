namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Tam : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Dap_an_ngan_hang_cau_hoi",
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
                .ForeignKey("dbo.Ngan_hang_cau_hoi", t => t.Id_cauhoi, cascadeDelete: true)
                .Index(t => t.Id_cauhoi);
            
            CreateTable(
                "dbo.Ngan_hang_cau_hoi",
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
                        UserID = c.Guid(nullable: false),
                        Ngan_hang_cau_hoi_Id_cauhoi = c.Int(),
                    })
                .PrimaryKey(t => t.Id_cauhoi)
                .ForeignKey("dbo.Ngan_hang_cau_hoi", t => t.Ngan_hang_cau_hoi_Id_cauhoi)
                .Index(t => t.Ngan_hang_cau_hoi_Id_cauhoi);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Dap_an_ngan_hang_cau_hoi", "Id_cauhoi", "dbo.Ngan_hang_cau_hoi");
            DropForeignKey("dbo.Ngan_hang_cau_hoi", "Ngan_hang_cau_hoi_Id_cauhoi", "dbo.Ngan_hang_cau_hoi");
            DropIndex("dbo.Ngan_hang_cau_hoi", new[] { "Ngan_hang_cau_hoi_Id_cauhoi" });
            DropIndex("dbo.Dap_an_ngan_hang_cau_hoi", new[] { "Id_cauhoi" });
            DropTable("dbo.Ngan_hang_cau_hoi");
            DropTable("dbo.Dap_an_ngan_hang_cau_hoi");
        }
    }
}
