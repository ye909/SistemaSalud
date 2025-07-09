using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaSalud.Module
{
    public  class RegistroUser
    {
        public object Genero { get; internal set; }
        public object Telefono { get; internal set; }
        public object Nombres { get; internal set; }
        public object Apellidos { get; internal set; }
        public object TipoDocumento { get; internal set; }
        public object Documento { get; internal set; }
        public object Direccion { get; internal set; }
        public string Email { get; internal set; }
        public string Contraseña { get; set; }
        public string Eps { get; internal set; }
    }
}
