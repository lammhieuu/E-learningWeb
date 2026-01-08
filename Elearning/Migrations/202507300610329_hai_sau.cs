namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class hai_sau : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Bai_hoc_file_Progress",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Bai_hoc_fileId = c.Int(nullable: false),
                        UserId = c.Guid(nullable: false),
                        DurationWatched = c.Time(nullable: false, precision: 7),
                        LastUpdated = c.DateTime(nullable: false),
                        IsPassed = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Bai_hoc_file", t => t.Bai_hoc_fileId, cascadeDelete: true)
                .Index(t => t.Bai_hoc_fileId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Bai_hoc_file_Progress", "Bai_hoc_fileId", "dbo.Bai_hoc_file");
            DropIndex("dbo.Bai_hoc_file_Progress", new[] { "Bai_hoc_fileId" });
            DropTable("dbo.Bai_hoc_file_Progress");
        }
    }
}
