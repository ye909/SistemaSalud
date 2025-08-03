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
    public partial class frmprincipal : Form
    {
        public frmprincipal()
        {
            InitializeComponent();
        }

        private void label19_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmprincipal_Load(object sender, EventArgs e)
        {
                string imaggesfondo = @"C:\Users\alexy\OneDrive\Imágenes\Muejeres salud.png ";
               pictureBox1.Image =Image.FromFile(imaggesfondo);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmLoguin frmLoguin = new FrmLoguin();
            frmLoguin.ShowDialog();
          
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Hide();
            ocutarpictureBox();


            //// Mostrar fondo oscuro

            //Fondo fondo = new Fondo();         
            //this.Show();

            // Mostrar formulario encima
            frmRegistro form2 = new frmRegistro();

            //// Configurar para que aparezca centrado sobre el fondo
            //form2.StartPosition = FormStartPosition.CenterScreen;

            //// Establecer el dueño (owner) para que se quede al frente del fondo
            //form2.Owner = fondo;

            // Mostrar el formulario como modal
            form2.ShowDialog();

            //// Cuando se cierre Form2, cerramos el fondo
            //fondo.Close();
        }

        private void PanelPrincipal_Paint(object sender, PaintEventArgs e)
        {

        }
       
        public void ocutarpictureBox()
        {
            pictureBox1.Visible = false;
            btnInicio.Visible = false;
            LbTitulo.Visible = false;
           // LbRegistro..Visible = false;
            //label3.Visible = false;
            //label4.Visible = false;
            //label5.Visible = false;
            //label6.Visible = false;
            //label7.Visible = false;
            //label8.Visible = false;
            //label9.Visible = false;
        }




        //public void AbrirFormEnPanel(object formhijo)
        //{
        //    if (this.PanelPrincipal.Controls.Count > 0)
        //        this.PanelPrincipal.Controls.RemoveAt(0);
        //    Form fh = formhijo as Form;
        //    fh.TopLevel = false;
        //    fh.Dock = DockStyle.Fill;
        //    this.PanelPrincipal.Controls.Add(fh);
        //    this.PanelPrincipal.Tag = fh;
        //    fh.Show();
        //}
}
}