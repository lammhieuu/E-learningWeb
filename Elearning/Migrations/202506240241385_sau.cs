 namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class sau : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Mien_Kien_thuc_khoa_hoc",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Id_khoahoc = c.Int(nullable: false),
                        Id_mien_kien_thuc = c.Int(nullable: false),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        CreateDate = c.DateTime(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Khoa_hoc", t => t.Id_khoahoc, cascadeDelete: true)
                .ForeignKey("dbo.Mien_kien_thuc", t => t.Id_mien_kien_thuc, cascadeDelete: true)
                .Index(t => t.Id_khoahoc)
                .Index(t => t.Id_mien_kien_thuc);
            
            CreateTable(
                "dbo.Mien_kien_thuc",
                c => new
                    {
                        Id_mien_kien_thuc = c.Int(nullable: false, identity: true),
                        Ten_mien_kien_thuc = c.String(),
                        Mo_ta = c.String(),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        Modify_Date = c.DateTime(nullable: false),
                        Status = c.Boolean(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        UserID = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.Id_mien_kien_thuc);
            
            DropColumn("dbo.Lop_hoc", "UserID");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Lop_hoc", "UserID", c => c.Guid(nullable: false));
            DropForeignKey("dbo.Mien_Kien_thuc_khoa_hoc", "Id_mien_kien_thuc", "dbo.Mien_kien_thuc");
            DropForeignKey("dbo.Mien_Kien_thuc_khoa_hoc", "Id_khoahoc", "dbo.Khoa_hoc");
            DropIndex("dbo.Mien_Kien_thuc_khoa_hoc", new[] { "Id_mien_kien_thuc" });
            DropIndex("dbo.Mien_Kien_thuc_khoa_hoc", new[] { "Id_khoahoc" });
            DropTable("dbo.Mien_kien_thuc");
            DropTable("dbo.Mien_Kien_thuc_khoa_hoc");
        }
    }
}
