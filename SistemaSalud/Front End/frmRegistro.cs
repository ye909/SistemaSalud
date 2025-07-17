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
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaSalud.Front_End
{
    public partial class frmRegistro : Form
    {
        // Lista persistente a nivel de clase
        private List<string> archivosGuardados = new List<string>();

        ConexionCitas conexion = new ConexionCitas();
        public frmRegistro()
        {
            InitializeComponent();

            btnSiguiente1.Click += button1_Click;
       
        }
        private int pasoActual = 0;
        private RegistroUser nuevoRegistro = new RegistroUser();
        private void button2_Click(object sender, EventArgs e)
        {
            nuevoRegistro.FechaNacimiento = DtFecha.Value.ToString("yyyy-MM-dd");
            nuevoRegistro.TelefonoContactoEmergencia = TxtTelefonoContactoEmergencia.Text;
            nuevoRegistro.ParentescoContactoEmergencia = CbParentescoContactoEmergencia.Text;
            nuevoRegistro.ApellidosEmergencia = TxtApellidosEmergencia.Text;
            nuevoRegistro.NombresEmergencia = TxtNombresEmergencia.Text;
            nuevoRegistro.FechaRegistro = DateTime.Now;
            nuevoRegistro.RH = CbTipoSangre.Text; // Corrección importante


            // Ahora sí, insertar
            conexion.insertResgistro(nuevoRegistro);
            MessageBox.Show("Registro exitoso. Por favor, inicie sesión para continuar.");
            this.Hide();
            new FrmLoguin().ShowDialog();



        }

        private void PanelRegistro_Paint(object sender, PaintEventArgs e)
        {
            CbGenero.Items.Clear();
            CbGenero.Items.Add("Selecione el Genero ");
            CbGenero.Items.Add("Masculino");
            CbGenero.Items.Add("Femenino");
            CbGenero.SelectedIndex = 0;


        }
        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtApellido.Text))
            {
                MessageBox.Show("Valida algun campo esta vasido");

                return;

            }
            if (!int.TryParse(TxtTelefonoR.Text, out int telefono))
            {
                MessageBox.Show("El teléfono ingresado no es válido.");
                return;
            }
            pasoActual++;

            // Limitar el número máximo de pasos
            if (pasoActual > 3)
                pasoActual = 3;

            // Mostrar el panel correspondiente y el PictureBox
            switch (pasoActual)
            {
                case 0:
                    PanelRegistro.Visible = true;
                    break;

                case 1:
                    // Guardar datos
                 
                    nuevoRegistro.Nombres = TxtNombre.Text;
                    nuevoRegistro.Apellidos = TxtApellido.Text;
                    nuevoRegistro.TipoDocumento = cbTipoDocumento.Text;
                    nuevoRegistro.Documento = TxtDocumentoR.Text;
                    nuevoRegistro.Direccion = TxtDirecccionR.Text;
                    nuevoRegistro.Telefono = TxtTelefonoR.Text;
                    nuevoRegistro.Genero = CbGenero.SelectedItem?.ToString();
                    nuevoRegistro.Email = TxtEmail.Text;
                    nuevoRegistro.Contraseña = TxtPassword.Text;
                    nuevoRegistro.Eps = TxtEps.Text;

                    // Mostrar p1
                    P1.Visible = true;
                    break;

                case 2:
                    // Mostrar p2
                    P2.Visible = true;
                    break;

                case 3:
                    DatosCiente.Visible = true;
                  
                    Ralla1.ForeColor = Color.Green;

                    // Mostrar p3
                    P3.Visible = true;
                    break;
            }
        }

        private void validarPanel(){

            PanelRegistro.Visible = true;
            DatosCiente.Visible = false;
            panelArchivos.Visible = false;

        }

        private void frmRegistro_Load(object sender, EventArgs e)
        {
            validarPanel();



            VerImagen();
            Imagen();
        }
        public void Imagen()
        {
            this.P1.Image = this.imBotones.Images[0];
            this.P2.Image = this.imBotones.Images[1];
            this.P3.Image = this.imBotones.Images[2];
        }
        public void VerImagen()
        {
           
            this.P2.Visible = false;
            this.P3.Visible = false;
        }
        private void panelAvace1_Paint(object sender, PaintEventArgs e)
        {
        

           
        }

        private void button1_Click(object sender, EventArgs e)
        {
   
            pasoActual++;

            // Limitar el número máximo de pasos
            if (pasoActual > 3)
                pasoActual = 3;
            // Mostrar el panel correspondiente
            switch (pasoActual)
            {
                case 1:
                    PanelRegistro.Visible = true;
                    
                    break;
                case 2:
                    panelArchivos.Visible = true;
                    this.P2.Visible = true;

                    Ralla1.ForeColor = Color.Green;

                    nuevoRegistro.Rutas = TxtRuta.Text;
                    nuevoRegistro.Estencion = TxtEstencion.Text;


                    label7.Visible = true;
                  
                    break;
                case 3:
                    DatosCiente.Visible = true;
                    this.P3.Visible = true;
                    LbRegistro.Visible = false;
                    Ralla2.ForeColor = Color.Green;
                    break;
               
            }
          
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }
    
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
                      
                    }
                    else
                    {
                        MessageBox.Show($"El archivo '{Path.GetFileName(ruta)}' no es un PDF válido.", "Archivo inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }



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

        private void label21_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            button1.Click += button2_Click_1;


        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            // Disminuir el paso actual
            pasoActual--;

      
            // Mostrar el panel correspondiente
            switch (pasoActual)
            {
                case 0:
                    PanelRegistro.Visible = true;
                    break;

                case 1:
                    P2.Visible = false;
                    panelArchivos.Visible = false;
                    Ralla2.Visible = false;
                    break;
               
                case 2:
                    P3.Visible = false;
                    DatosCiente.Visible = false;
                    break;

              default:
                    pasoActual = 0;
                    validarPanel();
                    break;
            }
        }

        private void TxtApellidosEmergencia_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
           Application.Exit();
        }

        private void label15_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
