namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class hai_tam : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Khoa_hoc", "Dieu_kien_thi", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Khoa_hoc", "Dieu_kien_thi");
        }
    }
}
