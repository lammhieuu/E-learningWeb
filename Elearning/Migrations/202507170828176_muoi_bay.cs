namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class muoi_bay : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Mien_Kien_thuc_cau_hoi", "Id_cauhoi", "dbo.Cau_hoi_khoa_hoc");
        }
        
        public override void Down()
        {
            AddForeignKey("dbo.Mien_Kien_thuc_cau_hoi", "Id_cauhoi", "dbo.Cau_hoi_khoa_hoc", "Id_cauhoi", cascadeDelete: true);
        }
    }
}
