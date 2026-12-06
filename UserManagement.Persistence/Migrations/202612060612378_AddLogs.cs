namespace UserManagement.Persistence.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddLogs : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Logs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Level = c.String(nullable: false, maxLength: 20),
                        Message = c.String(nullable: false, maxLength: 2000),
                        ExceptionType = c.String(maxLength: 300),
                        StackTrace = c.String(),
                        Source = c.String(maxLength: 300),
                        UserName = c.String(maxLength: 256),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Logs");
        }
    }
}
