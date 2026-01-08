namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class muoi_ba : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Luat_Dethi_khoahoc",
                c => new
                    {
                        Id_dethi = c.Int(nullable: false),
                        SlDe = c.Int(nullable: false),
                        SlBinhThuong = c.Int(nullable: false),
                        SlKho = c.Int(nullable: false),
                        Createby = c.Guid(nullable: false),
                        Updateby = c.Guid(nullable: false),
                        Modifyby = c.Guid(nullable: false),
                        Modify_Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id_dethi)
                .ForeignKey("dbo.Dethi_khoahoc", t => t.Id_dethi)
                .Index(t => t.Id_dethi);
            
            AddColumn("dbo.AspNetUsers", "Status", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Luat_Dethi_khoahoc", "Id_dethi", "dbo.Dethi_khoahoc");
            DropIndex("dbo.Luat_Dethi_khoahoc", new[] { "Id_dethi" });
            DropColumn("dbo.AspNetUsers", "Status");
            DropTable("dbo.Luat_Dethi_khoahoc");
        }
    }
}
