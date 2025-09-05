using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace ConsultaCliente.Models
{
    public class ClienteContext : DbContext
    {
        public ClienteContext() : base("name=EscuelaDBConnection") { 
        }
        public DbSet<Alumno> Alumnos { get; set; }
    }
}