using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Proyecto_de_bd.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Correo { get; set; }
        public string Clave { get; set; }
        public string Nombre { get; set; }

        public string Confirmar_clave { get; set; }  
    }
}