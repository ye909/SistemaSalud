using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaSalud.Controles
{
    public partial class Horas : UserControl
    {
        public Horas()
        {
            InitializeComponent();
        }

        private void Horas_Load(object sender, EventArgs e)
        {
            horarioSalud();
        }
        public void horarioSalud()
        {
            string ControlesSalud = "Server= DESKTOP-9GDVFAJ\\SQLEXPRESS;Database=SisemaSalud;Trusted_Connection=True";

            try
            {
                using (SqlConnection conexion = new SqlConnection(ControlesSalud))
                {
                    SqlDataAdapter VerBd = new SqlDataAdapter("SELECT * FROM Horarios", conexion);
                    DataTable dt = new DataTable();
                    VerBd.Fill(dt);
                    CbHorarios.DisplayMember = "Horario";
                    CbHorarios.ValueMember = "Id"; // Si tienes una columna ID, opcional
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los horarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
