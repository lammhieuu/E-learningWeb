namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class hai_mot : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Bai_hoc_file", "Loai_file_goc", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Bai_hoc_file", "Loai_file_goc");
        }
    }
}
