namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ba_tam : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Khoa_hoc_rating",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Id_khoahoc = c.Int(nullable: false),
                        UserId = c.String(maxLength: 128),
                        Rating = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Khoa_hoc", t => t.Id_khoahoc, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId)
                .Index(t => t.Id_khoahoc)
                .Index(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Khoa_hoc_rating", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.Khoa_hoc_rating", "Id_khoahoc", "dbo.Khoa_hoc");
            DropIndex("dbo.Khoa_hoc_rating", new[] { "UserId" });
            DropIndex("dbo.Khoa_hoc_rating", new[] { "Id_khoahoc" });
            DropTable("dbo.Khoa_hoc_rating");
        }
    }
}
