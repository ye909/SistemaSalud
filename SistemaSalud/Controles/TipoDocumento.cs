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
    public partial class TipoDocumento : UserControl
    {
        public TipoDocumento()
        {
            InitializeComponent();
        }

        private void TipoDocumento_Load(object sender, EventArgs e)
        {
            string Linkconexionestado = "Server=DESKTOP-9GDVFAJ\\SQLEXPRESS;Database=ControlesApp;Trusted_Connection=True";

            using (SqlConnection conexion =new SqlConnection (Linkconexionestado))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM  TipoDocumento", conexion);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                cbTipoDocumento.DataSource = dataTable;
                cbTipoDocumento.DisplayMember = "Nombre"; // Nombre de la columna que quieres mostrar
                cbTipoDocumento.ValueMember= "IdTipoDocumento"; // Nombre de la columna que quieres usar como valor
            }
        }
    }
}
