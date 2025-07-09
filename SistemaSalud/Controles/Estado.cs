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
    public partial class Estado : UserControl
    {
        public Estado()
        {
            InitializeComponent();
        }

        private void Estado_Load(object sender, EventArgs e)
        {
            selectEstado();
        }
        public void selectEstado()
        {
            string Linkconexionestado = "Server=DESKTOP-9GDVFAJ\\SQLEXPRESS;Database=ControlesApp;Trusted_Connection=True";
            using (SqlConnection conexionestado = new SqlConnection(Linkconexionestado))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("select * from Estado",conexionestado);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                CbEstado.DataSource = dt;
                CbEstado.DisplayMember = "Estado";
                CbEstado.ValueMember = "idEsado";
            }




     



        }
    }
}
