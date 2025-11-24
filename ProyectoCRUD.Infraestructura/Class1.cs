using System.Collections.Generic;
using System.Data;
using Microsoft.EntityFrameworkCore;
using ProyectoCRUD.Dominio.Entidades;


namespace ProyectoCRUD.Infraestructura
{
    public class Class1
    {

        public class AppDbContext : DbContext
        {
            public DbSet<Role> Roles { get; set; }
            public DbSet<Usuario> Usuarios { get; set; }

            protected override void OnConfiguring(DbContextOptionsBuilder options)
            {
                options.UseSqlite("Data Source=crud.db");
            }
        }
}
