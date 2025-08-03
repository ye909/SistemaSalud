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
       
        public Form1()
        {
            InitializeComponent();
        }
        private int pasoActual = 0;
        private void Form1_Load(object sender, EventArgs e)
        {
          


        }
   
        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            



            //Module.VSCitas nuevaCita = new Module.VSCitas
            //{
            //    Nombres = TxtNombres.Text,
            //    Apellidos = TxtApellidos.Text,
            //    Documento = TxtDocumento.Text,
            //    TipoDocumento = tipoDocumento1.ToString(),
            //    Telefono = TxtTelefono.Text,
            //    Observacion= TxtObservacion.Text,
            //    Horario = horarios1.Text, 
            //    MotivoCita = TxtMotivoCita.Text,
            //    FechaCita = dtpFechaCita.Value.ToString("yyyy-MM-dd HH:mm")
            //};

           
            // ConexionBD.ConexionCitas conexionCitas = new ConexionBD.ConexionCitas();
            // conexionCitas.InsertCitas(nuevaCita);
            //this.Close();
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
          FrmCitas frmCitas = new FrmCitas();
            Abrirpanel( frmCitas);
        }

    
        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (button1 !=null)
            {
                button1.Visible = true;
            }
            else
            {
                MessageBox.Show("a");
            }



            FrmHistoria frmHistoria = new FrmHistoria();  
                        Abrirpanel(frmHistoria);
        }
        private void Abrirpanel(object hijo)
        {
            if (this.panelControl.Controls.Count > 0)this.panelControl.Controls.Clear();
            {
                Form form = hijo as Form;
                if (form != null)
                {
                    form.TopLevel = false;
                    form.FormBorderStyle = FormBorderStyle.None;
                    form.Dock = DockStyle.Fill;
                    this.panelControl.Controls.Add(form);
                    this.panelControl.Tag = form;
                    form.Show();
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FrmHistoria historia = new FrmHistoria();
            Abrirpanel(historia);
        }

        private void panelControl_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            FrmFormulacionMedica frmFormulacionMedica = new FrmFormulacionMedica();
            Abrirpanel(frmFormulacionMedica);
        }
    }
}
