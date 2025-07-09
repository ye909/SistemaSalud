using SistemaSalud.ConexionBD;
using SistemaSalud.Controles;
using SistemaSalud.Front_End;
using SistemaSalud.Module;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace SistemaSalud
{
    public partial class Form1 : Form
    {
        //private int pasoActual = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //OcultarTodosLosPaneles();

            //
            //if (panel3 !=null)
            //{
            //    panel3.Cursor = Cursors.Arrow;
            //    panel3.Visible = false;
            //}
         

        }
        //private void OcultarTodosLosPaneles()
        //{
           
        //    PanelAgendaCitas.Visible = false;
        //    PanelRegistro.Visible = false;
        //    PanelPrincipal.Visible = true;
        //}
        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {




 
            Module.VSCitas nuevaCita = new Module.VSCitas
            {
                Nombres = TxtNombres.Text,
                Apellidos = TxtApellidos.Text,
                Documento = TxtDocumento.Text,
                TipoDocumento = tipoDocumento1.ToString(),
                Telefono = TxtTelefono.Text,
                Observacion= TxtObservacion.Text,
                Horario = horarios1.Text, 
                MotivoCita = TxtMotivoCita.Text,
                FechaCita = dtpFechaCita.Value.ToString("yyyy-MM-dd HH:mm")
            };

           
             ConexionBD.ConexionCitas conexionCitas = new ConexionBD.ConexionCitas();
             conexionCitas.InsertCitas(nuevaCita);
            this.Close();
        }

        private void PanelAgendaMédica_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmCitasUser frmCitas = new frmCitasUser();

            frmCitas.ShowDialog();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
        }

        private void CbGenero_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void PanelRegistro_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
           

            //pasoActual++;

            //if (pasoActual > 2)
             

            //OcultarTodosLosPaneles();

            //switch (pasoActual)
            //{
            //    case 0:
            //        PanelAgendaCitas.Visible = true;
            //        break;
            //    case 1:
            //        PanelRegistro.Visible = true;
                
                 
            //        break;
            //    case 2:
            //        PanelPrincipal.Visible = false;
            //        break;
            //}
        }

        private void label19_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click_2(object sender, EventArgs e)
        {
            FrmLoguin frmLoguin =new FrmLoguin();
            frmLoguin.ShowDialog();
            this.Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            PanelAgendaCitas.Visible = true;
        }
    }
}
