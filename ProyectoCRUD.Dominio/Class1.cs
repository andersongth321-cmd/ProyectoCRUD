using System.Data;

namespace ProyectoCRUD.Dominio
{
    public class Class1
    {

     
        
            public int Id { get; set; }
            public string Nombre { get; set; }
       
    
        public class Usuario
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Correo { get; set; }
            public int RoleId { get; set; }

            public Role Role { get; set; }
        }
    }

}
    


