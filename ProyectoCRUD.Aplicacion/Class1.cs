using Microsoft.EntityFrameworkCore;
using ProyectoCRUD.Dominio.Entidades;
using ProyectoCRUD.Infraestructura.Data;
using System;
using System.Data;

namespace ProyectoCRUD.Aplicacion.Servicios
{
    public class RoleService
    {
        public async Task<List<Role>> ObtenerRoles()
        {
            using var db = new AppDbContext();
            return await db.Roles.ToListAsync();
        }

        public async Task CrearRol(string nombre)
        {
            using var db = new AppDbContext();
            var rol = new Role { Nombre = nombre };
            db.Roles.Add(rol);
            await db.SaveChangesAsync();
        }

        public async Task ActualizarRol(int id, string nuevoNombre)
        {
            using var db = new AppDbContext();
            var rol = await db.Roles.FindAsync(id);

            if (rol == null)
                throw new Exception("Rol no encontrado.");

            rol.Nombre = nuevoNombre;
            await db.SaveChangesAsync();
        }
    }
}
