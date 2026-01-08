namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class hai_tu : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Chitiet_baithi_khoahoc", "Id_DapAn_Chon", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Chitiet_baithi_khoahoc", "Id_DapAn_Chon", c => c.Int(nullable: false));
        }
    }
}
