namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ba_sau : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Khoa_hoc", "Id_lophoc", "dbo.Lop_hoc");
            DropForeignKey("dbo.LopHoc_User", "Id_lophoc", "dbo.Lop_hoc");
            DropIndex("dbo.Khoa_hoc", new[] { "Id_lophoc" });
            DropIndex("dbo.LopHoc_User", new[] { "Id_lophoc" });
            CreateTable(
                "dbo.Khoa_hoc_User",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Id_khoahoc = c.Int(nullable: false),
                        UserId = c.Guid(nullable: false),
                        JoinDate = c.DateTime(nullable: false),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Khoa_hoc", t => t.Id_khoahoc, cascadeDelete: true)
                .Index(t => t.Id_khoahoc);
            
            AddColumn("dbo.Khoa_hoc", "Gia_tien", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            DropColumn("dbo.Khoa_hoc", "Id_lophoc");
            DropTable("dbo.Lop_hoc");
            DropTable("dbo.LopHoc_User");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.LopHoc_User",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Id_lophoc = c.Int(nullable: false),
                        UserId = c.Guid(nullable: false),
                        JoinDate = c.DateTime(nullable: false),
                        IsDeleted = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Lop_hoc",
                c => new
                    {
                        Id_lophoc = c.Int(nullable: false, identity: true),
                        Ten_lop = c.String(),
                        Mo_ta = c.String(),
                        Ma_lop = c.String(),
                        IsFree = c.Boolean(nullable: false),
                        Price = c.Decimal(precision: 18, scale: 2),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        Modify_Date = c.DateTime(nullable: false),
                        Status = c.Boolean(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id_lophoc);
            
            AddColumn("dbo.Khoa_hoc", "Id_lophoc", c => c.Int(nullable: false));
            DropForeignKey("dbo.Khoa_hoc_User", "Id_khoahoc", "dbo.Khoa_hoc");
            DropIndex("dbo.Khoa_hoc_User", new[] { "Id_khoahoc" });
            DropColumn("dbo.Khoa_hoc", "Gia_tien");
            DropTable("dbo.Khoa_hoc_User");
            CreateIndex("dbo.LopHoc_User", "Id_lophoc");
            CreateIndex("dbo.Khoa_hoc", "Id_lophoc");
            AddForeignKey("dbo.LopHoc_User", "Id_lophoc", "dbo.Lop_hoc", "Id_lophoc", cascadeDelete: true);
            AddForeignKey("dbo.Khoa_hoc", "Id_lophoc", "dbo.Lop_hoc", "Id_lophoc", cascadeDelete: true);
        }
    }
}
