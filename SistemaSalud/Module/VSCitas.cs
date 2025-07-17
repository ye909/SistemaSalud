using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaSalud.Module
{
    public class VSCitas
    {
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Documento { get; set; }
        public string TipoDocumento { get; set; }
        public string Telefono { get; set; }
        public string MotivoCita { get; set; }
        public DateTime FechaCita { get; set; }
        public string PasoActual{ get; set; }
        public string Estado { get; internal set; }
        public string Horario { get; internal set; }
        public object Observacion { get; internal set; }
        public object Direcccion { get; internal set; }
        public string Genero { get; internal set; }
   
        public string Email { get; internal set; }
    }
}
