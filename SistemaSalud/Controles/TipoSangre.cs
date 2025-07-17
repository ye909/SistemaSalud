using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaSalud.Controles
{
    public partial class TipoSangre : UserControl
    {
        public TipoSangre()
        {
            InitializeComponent();
        }

        private void TipoSangre_Load(object sender, EventArgs e)
        {
            CbTipoSangre.Items.Clear(); // Limpia los elementos existentes en el ComboBox
            CbTipoSangre.Items.Add("Seleccione Tipo Sangre");
            CbTipoSangre.Items.Add("A+");
            CbTipoSangre.Items.Add("A-");
            CbTipoSangre.Items.Add("B+");
            CbTipoSangre.Items.Add("B-");
            CbTipoSangre.Items.Add("O+");
            CbTipoSangre.Items.Add("O-");
            CbTipoSangre.Items.Add("AB+");
            CbTipoSangre.Items.Add("AB-");
            CbTipoSangre.SelectedIndex = 0; // Selecciona el prim
        }

        private void CbTipoSangre_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
