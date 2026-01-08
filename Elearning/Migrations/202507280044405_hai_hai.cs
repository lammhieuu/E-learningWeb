namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class hai_hai : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Bai_hoc_file", "Loai_file_goc");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Bai_hoc_file", "Loai_file_goc", c => c.String());
        }
    }
}
