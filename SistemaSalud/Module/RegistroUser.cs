using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaSalud.Module
{
    public  class RegistroUser
    {


        public string Nombres { get;  set; }
        public string Apellidos { get;set; }
        public string TipoDocumento { get; set; }
        public string Documento { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string Email { get;  set; }
        public string Genero { get;  set; }
        public string Contraseña { get; set; }
        public string Eps { get;  set; }

        /// //

     
        public string Ciudad { get; set; }
        public string EstadoCivil { get;  set; }
        public string Nacionalidad { get;  set; }
       public string Alergias { get;  set; }
        public string Medicamentos { get;  set; }
        public string Peso { get;  set; }
        public string Estatura { get;  set; }
        public string Estado { get; set; }      
        public string EnfermedadesCronicas { get; set; }
        public string  FechaNacimiento { get;  set; }
        public string Rol { get; set; }
        public DateTime FechaRegistro { get; set; }


        /// /

        public string Estencion { get; internal set; }
        public string Rutas { get; internal set; }
        ///        /// 
   


        public string ApellidosEmergencia { get; set; }
        public string NombresEmergencia { get; set; }
        public string TelefonoEmergencia { get; internal set; }
        public string ParentescoEmergencia { get; internal set; }


    }
}
