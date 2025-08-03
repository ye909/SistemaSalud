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
    public partial class FrmFormulacionMedica : Form
    {
        public FrmFormulacionMedica()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtNombrePaciente.Text) && string.IsNullOrEmpty(TxtDocumentopaciente.Text))
            {
                MessageBox.Show("Los campos no pueden estar Vacidos");
                return;
            }
            MessageBox.Show("aa");
           
            string nombre = TxtNombrePaciente.Text.Trim();  // Suponiendo que el nombre viene de un TextBox

            ConexionBD.ConexionCitas datos = new ConexionBD.ConexionCitas();
            if (!string.IsNullOrEmpty(nombre))
            {
                DataTable tipo = datos.selectFormulacionMedica(nombre);
               
                if (tipo.Rows.Count > 0)
                {
                  
                    DataRow fila = tipo.Rows[0];  // Obtener la primera fila

                    LbMoivoCita.Text = fila["MotivoCita"].ToString(); 
                    LbNombre.Text = fila["NombrePaciente"].ToString();
                   LbFechaAsignada.Text = Convert.ToDateTime(fila["FechaAsignacion"]).ToString("dd/MM/yyyy");
                    LbNombreMedico.Text = fila["NombreMedico"].ToString();
                    LblTratamiento.Text = fila["Tratamiento"].ToString();
                    LbObservaciones.Text = fila["Observaciones"].ToString();
                    LbDiagnostico.Text = fila["Diagnostico"].ToString();
                    LblDocumentoPaciente.Text = fila["DocumentoPaciente"].ToString();
                    LbEspecialidadMedico.Text = fila["EspecialidadMedico"].ToString();
                    LbFechaConsulta.Text = Convert.ToDateTime(fila["FechaConsulta"]).ToString("dd/MM/yyyy");
                }
           
                else
                {
                    MessageBox.Show("No se encontraron datos para ese paciente.");
                }
            }
            else
            {
                MessageBox.Show("Por favor ingrese un nombre de paciente.");
            }


        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void FrmFormulacionMedica_Load(object sender, EventArgs e)
        {

        }

        private void LbFechaAsignada_Click(object sender, EventArgs e)
        {

        }

        private void LblTratamiento_Click(object sender, EventArgs e)
        {

        }

        private void panelDatospasienteMedico_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
