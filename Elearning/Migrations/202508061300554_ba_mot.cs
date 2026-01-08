namespace Elearning.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ba_mot : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DM_phuong_xa",
                c => new
                    {
                        Id_phuong_xa = c.Int(nullable: false, identity: true),
                        Ten_phuong_xa = c.String(nullable: false, maxLength: 200),
                        Id_tinh_thanh_Pho = c.Int(nullable: false),
                        IsDelete = c.Boolean(nullable: false),
                        CreateBy = c.Guid(nullable: false),
                        UpdateBy = c.Guid(nullable: false),
                        ModifyBy = c.Guid(),
                    })
                .PrimaryKey(t => t.Id_phuong_xa)
                .ForeignKey("dbo.DM_tinh_thanh_pho", t => t.Id_tinh_thanh_Pho, cascadeDelete: true)
                .Index(t => t.Id_tinh_thanh_Pho);
            
            CreateTable(
                "dbo.DM_tinh_thanh_pho",
                c => new
                    {
                        Id_tinh_thanh_Pho = c.Int(nullable: false, identity: true),
                        Ten_tinh_thanh_pho = c.String(),
                        IsDelete = c.Boolean(nullable: false),
                        CreateBy = c.Guid(nullable: false),
                        UpdateBy = c.Guid(),
                        ModifyBy = c.Guid(),
                    })
                .PrimaryKey(t => t.Id_tinh_thanh_Pho);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DM_phuong_xa", "Id_tinh_thanh_Pho", "dbo.DM_tinh_thanh_pho");
            DropIndex("dbo.DM_phuong_xa", new[] { "Id_tinh_thanh_Pho" });
            DropTable("dbo.DM_tinh_thanh_pho");
            DropTable("dbo.DM_phuong_xa");
        }
    }
}
