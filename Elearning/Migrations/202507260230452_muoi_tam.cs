namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class muoi_tam : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Lop_hoc", "Ma_lop", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Lop_hoc", "Ma_lop");
        }
    }
}
