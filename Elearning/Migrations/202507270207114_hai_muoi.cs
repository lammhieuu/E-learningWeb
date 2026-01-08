namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class hai_muoi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Bai_hoc_file", "VideoDescription", c => c.String());
            AddColumn("dbo.Bai_hoc_file", "ThumbnailUrl", c => c.String());
            AddColumn("dbo.Bai_hoc_file", "SiteName", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Bai_hoc_file", "SiteName");
            DropColumn("dbo.Bai_hoc_file", "ThumbnailUrl");
            DropColumn("dbo.Bai_hoc_file", "VideoDescription");
        }
    }
}
