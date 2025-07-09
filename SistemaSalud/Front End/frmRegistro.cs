using SistemaSalud.ConexionBD;
using SistemaSalud.Controles;
using SistemaSalud.Module;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaSalud.Front_End
{
    public partial class frmRegistro : Form
    {
        public frmRegistro()
        {
            InitializeComponent();
        }
        private int pasoActual = 0;
        private void button2_Click(object sender, EventArgs e)
        {
            FrmLoguin frmLoguin = new FrmLoguin();
            frmLoguin.ShowDialog();
            this.Close();

        }

        private void PanelRegistro_Paint(object sender, PaintEventArgs e)
        {
            CbGenero.Items.Clear();
            CbGenero.Items.Add("Selecione el Genero ");
            CbGenero.Items.Add("Masculino");
            CbGenero.Items.Add("Femenino");
            CbGenero.SelectedIndex = 0;
            panelAvace1.BackColor = Color.Green;
    
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {

           
        


           
            pasoActual++;

            // Limitar el número máximo de pasos
            if (pasoActual > 2)
                pasoActual = 2;
                 // Mostrar el panel correspondiente
            switch (pasoActual)
            {
                case 0:
                    PanelRegistro.Visible = true;
  
                    break;
                case 1:
                
                    panel2.Visible = true;
                    RegistroUser nuevoRegistro = new RegistroUser()
                    {
                      Nombres = TxtNombre.Text,
                      Apellidos = TxtApellido.Text,
                      TipoDocumento = tipoDocumento2.ToString(),
                      Documento = TxtDocumentoR.Text,
                      Direccion = TxtDirecccionR.Text,
                      Telefono = TxtTelefonoR.Text,
                      Genero = CbGenero.ValueMember.ToString(),
                      Email = TxtEmail.Text,
                        Contraseña = TxtPassword.Text,
                        Eps = TxtEps.Text,
                    };


                    ConexionCitas conexion = new ConexionCitas();

                    conexion.insertResgistro(nuevoRegistro);
                    MessageBox.Show("Registro exitoso. Por favor, inicie sesión para continuar.");
                    break;
                case 2:
                    panelArchivos.Visible = true;
             
                    break;
            }
        }
        private void validarPanel(){

            PanelRegistro.Visible = true;
            panelArchivos.Visible = false;
            panel2.Visible = false;

        }

        private void frmRegistro_Load(object sender, EventArgs e)
        {
            validarPanel();
        
   
      
          
        }

        private void panelAvace1_Paint(object sender, PaintEventArgs e)
        {
        

           
        }

        private void button1_Click(object sender, EventArgs e)
        {

            pasoActual++;

            // Limitar el número máximo de pasos
            if (pasoActual > 2)
                pasoActual = 2;
            // Mostrar el panel correspondiente
            switch (pasoActual)
            {
                case 0:
                    PanelRegistro.Visible = true;
              
                    break;
                case 1:
                    panel2.Visible = true;
                
                    break;
                case 2:
                    panelArchivos.Visible = true;
                    //panelAvace3.BackColor = Color.Green;
                    panelAvance2.BackColor = Color.Green;
                    break;
                   // case 3:

                    //panelAvace3.BackColor = Color.Green;
                    //panelAvace4.BackColor = Color.Green;
                    //break;
            }
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }
        // Lista persistente a nivel de clase
        private List<string> archivosGuardados = new List<string>();

        private void button3_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Selecciona archivos PDF";
            openFileDialog.Filter = "Archivos PDF (*.pdf)|*.pdf";
            openFileDialog.Multiselect = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string[] rutasArchivos = openFileDialog.FileNames;
          
                foreach (string ruta in rutasArchivos)
                {
                    string extension = Path.GetExtension(ruta).ToLower();

                    if (extension == ".pdf")
                    {
                        string nombreArchivo = Path.GetFileName(ruta);
                        string rutaDestino = Path.Combine( nombreArchivo);

                        // Validar si ya se guardó este archivo (por ruta original)
                        if (!archivosGuardados.Contains(ruta))
                        {
                            try
                            {
                                File.Copy(ruta, rutaDestino, true); // Sobrescribe si ya existe
                                archivosGuardados.Add(ruta); // Guardar la ruta original en la lista

                                // Actualizar la vista
                                TxtRuta.AppendText(ruta + Environment.NewLine);
                                TxtEstencion.Text = ".pdf";
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Error al guardar '{nombreArchivo}': {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            // Ya fue guardado, puedes ignorarlo o mostrar mensaje si lo deseas
                            // MessageBox.Show($"El archivo '{nombreArchivo}' ya fue agregado.", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show($"El archivo '{Path.GetFileName(ruta)}' no es un PDF válido.", "Archivo inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        //private void button3_Click(object sender, EventArgs e)
        //{


        //    OpenFileDialog openFileDialog = new OpenFileDialog();
        //    openFileDialog.Title = "Selecciona archivos PDF";
        //    openFileDialog.Filter = "Archivos PDF (*.pdf)|*.pdf";
        //    openFileDialog.Multiselect = true;

        //    if (openFileDialog.ShowDialog() == DialogResult.OK)
        //    {
        //        string[] rutasArchivos = openFileDialog.FileNames;
        //        List<string> rutasValidas = new List<string>();

        //        foreach (string ruta in rutasArchivos)
        //        {
        //            string extension = Path.GetExtension(ruta).ToLower();
        //            if (extension == ".pdf")
        //            {
        //                rutasValidas.Add(ruta);

        //            }
        //            else
        //            {
        //                MessageBox.Show($"El archivo '{Path.GetFileName(ruta)}' no es un PDF válido.", "Archivo inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //            }
        //        }

        //        if (rutasValidas.Count > 0)
        //        {
        //            // Ejemplo: Mostrar todas las rutas en un TextBox multilínea o ListBox
        //            TxtRuta.Text = string.Join(Environment.NewLine, rutasValidas);
        //            TxtEstencion.Text = ".pdf";
        //        }
        //    }
        //}



        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
           
        }

        private void panelArchivos_Paint(object sender, PaintEventArgs e)
        {
            CbGenero.Items.Clear();
            CbGenero.Items.Add("Selecione el Genero ");
            CbGenero.Items.Add("Masculino");
            CbGenero.Items.Add("Femenino");
            CbGenero.SelectedIndex = 0;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
          
        }

        private void TxtNombre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
