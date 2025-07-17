using SistemaSalud.ConexionBD;
using SistemaSalud.Module;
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
    public partial class FrmLoguin : Form
    {
        public FrmLoguin()
        {
            InitializeComponent();
        }

        // Variable de clase (fuera del método)
        int contador = 0;

        private bool animacionYaMostrada = false; // Esto va fuera del método (nivel de clase)

        private async void button4_Click(object sender, EventArgs e)
        {



           

            //if (string.IsNullOrWhiteSpace(TxtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            //{
            //    MessageBox.Show("Los campos no deben estar vacíos.");
            //    return;
            //}

            //RegistroUser loguinuser = new RegistroUser()
            //{
            //    Email = TxtEmail.Text,
            //    Contraseña = txtPassword.Text,
            //};
           
            //ConexionCitas conexionCitas = new ConexionCitas();
            //bool acceso = conexionCitas.ValidarLogin(loguinuser);

            //if (acceso)
            //{
                
           
                if (!animacionYaMostrada)
                {
                    ptCargar.Image = Image.FromFile(@"C:\Users\alexy\OneDrive\Imágenes\videos de mundos\videos gif\cargador de Gif.gif"); // Asegúrate que esta ruta exista
                    ptCargar.Visible = true;
                    await Task.Delay(2000);
                    ptCargar.Visible = false;

                    animacionYaMostrada = true; // Marcar que ya se mostró
                }
                Form1 form1 = new Form1();
                form1.ShowDialog();

                this.Close();
            }
            //else
            //{
            //    contador++; // Incrementar contador
            //    TxtEmail.Clear();
            //    txtPassword.Clear();
            //    TxtEmail.Focus();
            //    MessageBox.Show("El Email o Contraseña no es correcta");

        //    }
            
        //}

        private void FrmLoguin_Load(object sender, EventArgs e)
        {
           
           
                string rutaImagen = @"C:\Users\alexy\OneDrive\Imágenes\Enfermera.png"; // Cambia esta ruta
                pictureBox1.Image = Image.FromFile(rutaImagen);
           
          
        }

        private void x_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmRegistro frmRegistro = new frmRegistro();    
            frmRegistro.ShowDialog();
         
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            frmContraseña frmContraseña = new frmContraseña();
            frmContraseña.ShowDialog();
           

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void ptCargar_Click(object sender, EventArgs e)
        {

        }
    }
}
