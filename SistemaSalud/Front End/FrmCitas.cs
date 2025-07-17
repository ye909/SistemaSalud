using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaSalud.Front_End
{
    public partial class FrmCitas : Form
    {
        public FrmCitas()
        {
            InitializeComponent();
        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtNombres.Text) || string.IsNullOrEmpty(TxtApellidos.Text) || string.IsNullOrEmpty(TxtDocumento.Text) ||
                string.IsNullOrEmpty(TxtTipoDocumento.Text) || string.IsNullOrEmpty(TxtTelefono.Text) || string.IsNullOrEmpty(TxtMotivoCita.Text) ||
                string.IsNullOrEmpty(TxtObservacion.Text))
            {

                MessageBox.Show("Los campos no puede estar vacios");
                return;
            }
            if (dtpFechaCita.Value.Date < DateTime.Now.Date)
            {
                MessageBox.Show("Seleciona la fecha");
                return;
            }
            if (!int.TryParse(TxtTelefono.Text, out int Telefono))
            {
                MessageBox.Show("valida el campo debe ser  numerico y no vacio ");
                return;
            }
            Module.VSCitas cista = new Module.VSCitas();
        
            cista.Nombres= TxtNombres.Text;
            cista.Apellidos= TxtApellidos.Text;
            cista.Documento= TxtDocumento.Text;
            cista.TipoDocumento = TxtTipoDocumento.Text;
            cista.Telefono=TxtTelefono.Text;
            cista.MotivoCita = TxtMotivoCita.Text;
            cista.Horario = CbHorario.Text;
            cista.FechaCita = dtpFechaCita.Value;
            cista.Observacion= TxtObservacion.Text;

            ConexionBD.ConexionCitas dt= new ConexionBD.ConexionCitas();
            dt.InsertCitas(cista);
            MessageBox.Show("Su cita se fue creada exitosamente");
            this.Close();
        }

        private void TxtTelefono_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
