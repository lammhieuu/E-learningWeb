namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ba_hai : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "Id_thanhpho", c => c.Int(nullable: false));
            AddColumn("dbo.AspNetUsers", "Id_phuong_xa", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "Id_phuong_xa");
            DropColumn("dbo.AspNetUsers", "Id_thanhpho");
        }
    }
}
