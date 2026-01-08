namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class muoi_chin : DbMigration
    {
        public override void Up()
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
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Lop_hoc", t => t.Id_lophoc, cascadeDelete: true)
                .Index(t => t.Id_lophoc);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.LopHoc_User", "Id_lophoc", "dbo.Lop_hoc");
            DropIndex("dbo.LopHoc_User", new[] { "Id_lophoc" });
            DropTable("dbo.LopHoc_User");
        }
    }
}
