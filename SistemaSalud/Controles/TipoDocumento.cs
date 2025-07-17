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
            cbTipoDocumento.Items.Clear();
            cbTipoDocumento.Items.Add("Seleciones el Documento");
            cbTipoDocumento.Items.Add("Tarjeta de Identidad");
            cbTipoDocumento.Items.Add("Pasaporte");
            cbTipoDocumento.Items.Add("Registro");
            cbTipoDocumento.Items.Add("Cedula Ciudadania");
            cbTipoDocumento.SelectedIndex = 0;
        }
    }
}
