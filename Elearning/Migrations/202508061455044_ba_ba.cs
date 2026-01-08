namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ba_ba : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Dethi_khoahoc", "So_lan_thi", c => c.Int(nullable: false));
            AddColumn("dbo.Dethi_khoahoc", "Ket_qua_dat", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Dethi_khoahoc", "Ket_qua_dat");
            DropColumn("dbo.Dethi_khoahoc", "So_lan_thi");
        }
    }
}
