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
            string imaggesfondo = @"C:\Users\alexy\OneDrive\Imágenes\Mujeres enfermeras.png";
            pictureBox1.Image =Image.FromFile(imaggesfondo);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FrmLoguin frmLoguin = new FrmLoguin();
            frmLoguin.ShowDialog();
            this.Close();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            frmRegistro frmRegistro = new frmRegistro();
            frmRegistro.ShowDialog();
            this.Close();
        }
    }
}
