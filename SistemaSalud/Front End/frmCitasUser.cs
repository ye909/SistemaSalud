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
    public partial class frmCitasUser : Form
    {
        public frmCitasUser()
        {
            InitializeComponent();
        }

     
        private void button1_Click(object sender, EventArgs e)
        {
            ConexionCitas conexionCitas = new ConexionCitas();
            DataTable dataTable = conexionCitas.selectCitas();

            if (dataTable != null)
            {
                dataGridView1.DataSource = dataTable; // Clear existing data source
            }




        }

        private void frmCitasUser_Load(object sender, EventArgs e)
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false; // Allow only single row selection
        }

        private void button2_Click(object sender, EventArgs e)
        {

            ConexionCitas conexionCitas2 = new ConexionCitas();

            if (dataGridView1.SelectedRows.Count > 0)
            {

                int idCita = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["IdCita"].Value);
                conexionCitas2.EliminarCitas(idCita);
        }
    else
    {
        MessageBox.Show("Por favor selecciona una fila para eliminar.");
    }
}
    }
}


