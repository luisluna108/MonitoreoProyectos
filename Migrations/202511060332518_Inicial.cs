namespace MonitoreoProyectos.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Proyectos",
                c => new
                    {
                        Nombre = c.String(nullable: false, maxLength: 100),
                        FechaInicio = c.DateTime(nullable: false),
                        EstadoGeneral = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.Nombre);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Proyectos");
        }
    }
}
