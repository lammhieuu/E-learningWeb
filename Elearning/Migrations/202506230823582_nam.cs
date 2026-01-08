namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class nam : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Khoa_hoc", "Ten_khoa_hoc", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Khoa_hoc", "Ten_khoa_hoc");
        }
    }
}
