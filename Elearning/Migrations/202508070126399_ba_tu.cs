namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ba_tu : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Cauhoi_dethi_khoahoc", "File_dinh_kem", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Cauhoi_dethi_khoahoc", "File_dinh_kem");
        }
    }
}
