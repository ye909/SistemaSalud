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

        private void button4_Click(object sender, EventArgs e)
        {
            if (contador >= 3)
            {
                MessageBox.Show("Has superado el número máximo de intentos.");
                button4.Enabled = false;
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Los campos no deben estar vacíos.");
                return;
            }

            RegistroUser loguinuser = new RegistroUser()
            {
                Email = TxtEmail.Text,
                Contraseña = txtPassword.Text,
            };

            ConexionCitas conexionCitas = new ConexionCitas();
            bool acceso = conexionCitas.ValidarLogin(loguinuser);

            if (acceso)
            {
                Form1 form1 = new Form1();
                form1.ShowDialog();
                this.Close();
            }
            else
            {
                contador++; // Incrementar contador
                TxtEmail.Clear();
                txtPassword.Clear();
                TxtEmail.Focus();

                MessageBox.Show($"Correo o contraseña incorrectos. Intento {contador} de 3");

                if (contador >= 3)
                {
                    MessageBox.Show("Has superado el número máximo de intentos.");
                    button4.Enabled = false;
                }
            }
        }

        private void FrmLoguin_Load(object sender, EventArgs e)
        {
            try
            {
                string rutaImagen = @"C:\Users\alexy\OneDrive\Imágenes\Enfermera.png"; // Cambia esta ruta
                pictureBox1.Image = Image.FromFile(rutaImagen);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la imagen: " + ex.Message);
            }
        }

        private void x_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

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
    }
}
