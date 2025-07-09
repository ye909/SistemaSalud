using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaSalud.Controles
{
    public partial class Horarios : UserControl
    {
        public Horarios()
        {
            InitializeComponent();
        }

        private void Horarios_Load(object sender, EventArgs e)
        {
            selecthorarioSalud();
        }
        public void selecthorarioSalud()
        {
            string cadenaConexion = "Server=DESKTOP-9GDVFAJ\\SQLEXPRESS;Database=ControlesApp;Trusted_Connection=True";

            
                using (SqlConnection conexion = new SqlConnection(cadenaConexion))
                {
                    SqlDataAdapter adaptador = new SqlDataAdapter("SELECT * FROM Horarios", conexion);
                    DataTable dt = new DataTable();
                    adaptador.Fill(dt);

                    // Asegúrate de que el ComboBox esté inicializado antes de este punto
                    CbHorarios.DataSource = dt;
                    CbHorarios.DisplayMember = "Horario";      // Muestra el texto (ej: "8:00 AM")
                    CbHorarios.ValueMember = "idHorario";      // Valor interno (ej: 5)
                }
           
        }


    }
}
