namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class hai_ba : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Bai_hoc", "Thoi_gian_bai_Hoc", c => c.Time(nullable: false, precision: 7));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Bai_hoc", "Thoi_gian_bai_Hoc", c => c.String());
        }
    }
}
