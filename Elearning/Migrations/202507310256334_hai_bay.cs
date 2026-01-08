namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class hai_bay : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Bai_hoc_file_Progress", "Thoi_gian_dung_video", c => c.Time(nullable: false, precision: 7));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Bai_hoc_file_Progress", "Thoi_gian_dung_video");
        }
    }
}
