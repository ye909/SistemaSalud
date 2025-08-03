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

            //btnSiguiente1.Click += button1_Click;
            //btnsiguiente2.Click += button1_Click;
        }
        private int pasoActual = 0;
        private RegistroUser nuevoRegistro = new RegistroUser();
        private void button2_Click(object sender, EventArgs e)
        {
       
            //nuevoRegistro.TelefonoEmergencia = TxtTelefonoEmergencia.Text;
            //nuevoRegistro.ParentescoEmergencia = TxtParentescoEmergencia.Text;
            //nuevoRegistro.ApellidosEmergencia = TxtApellidosEmergencia.Text;
            //nuevoRegistro.NombresEmergencia = TxtNombresEmergencia.Text;
         
            //conexion.insertResgistro(nuevoRegistro);
          
            this.Hide();
            frmprincipal frm = new frmprincipal();
            frm.ShowDialog();
            this.Close();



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
            //if (string.IsNullOrEmpty(TxtApellido.Text))
            //{
            //    MessageBox.Show("Valida algun campo esta vasido");

            //    return;

            //}
            //if (!int.TryParse(TxtTelefonoR.Text, out int telefono))
            //{
            //    MessageBox.Show("El teléfono ingresado no es válido.");
            //    return;
            //}
            pasoActual++;

    
            if (pasoActual > 2)
                pasoActual = 2;

      
            switch (pasoActual)
            {
                case 0:
                    PanelRegistro.Visible = true;
                  
                    break;

                case 1:
             

                    nuevoRegistro.Nombres = TxtNombre.Text;
                    nuevoRegistro.Apellidos = TxtApellido.Text;
                    nuevoRegistro.TipoDocumento = TxtTipoDocumento.Text;
                    nuevoRegistro.Documento = TxtDocumentoR.Text;
                    nuevoRegistro.Direccion = TxtDirecccionR.Text;
                    nuevoRegistro.Telefono = TxtTelefonoR.Text;
                    nuevoRegistro.Genero = CbGenero.SelectedItem?.ToString();
                    nuevoRegistro.Email = TxtEmail.Text;
                    nuevoRegistro.Contraseña = TxtPassword.Text;
                    nuevoRegistro.Eps = TxtEps.Text;

                    //        // Mostrar p1
                    P2.Visible = true;
                    Ralla1.BackColor = Color.Green;
                    Ralla1.Visible= true;
                    PanelRegistro2.Visible = true;
                    break;

     
            }
        }

        private void validarPanel(){

            PanelRegistro.Visible = true;
            DatosCiente.Visible = false;
            panelArchivos.Visible = false;
            PanelRegistro2.Visible = false;
        }

        private void frmRegistro_Load(object sender, EventArgs e)
        {
            validarPanel();
            TipoDocumento();
            Estado();
            Role();
            VerImagen();
            Imagen();
        }

        private void TipoDocumento()
        {
            TxtTipoDocumento.Items.Clear();
            TxtTipoDocumento.Items.Add("Selecione el Documento");
            TxtTipoDocumento.Items.Add("Tarjeta de Identidad");
            TxtTipoDocumento.Items.Add("Pasaporte");
            TxtTipoDocumento.Items.Add("Registro Civil");
            TxtTipoDocumento.Items.Add("Cedula Ciudadania");
            TxtTipoDocumento.SelectedIndex = 0;
        }
        public void Imagen()
        {
            this.P1.Image = this.imBotones.Images[0];
            this.P2.Image = this.imBotones.Images[1];
            this.P3.Image = this.imBotones.Images[2];
            this.P4.Image = this.imBotones.Images[3];
        }
        public void VerImagen()
        {
           
            this.P2.Visible = false;
            this.P3.Visible = false;
            this.P4.Visible = false;
        }
        private void panelAvace1_Paint(object sender, PaintEventArgs e)
        {
        

           
        }

        private void button1_Click(object sender, EventArgs e)
        {
   
            pasoActual++;

            if (pasoActual > 1)
                pasoActual = 1;


            switch (pasoActual)
            {
                case 1:
                   

                    nuevoRegistro.Rutas = TxtRuta.Text;
                    nuevoRegistro.Estencion = TxtEstencion.Text;

                    Ralla3.BackColor = Color.Green;
                    Ralla3.Visible = true;
                    P4.Visible = true;
                    DatosCiente.Visible = true;
                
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
        private void Role()
        {
            CbRol.Items.Clear();
            CbRol.Items.Add("Selecione el rol");
            CbRol.Items.Add("Administrador");
            CbRol.Items.Add("Medico");
            CbRol.Items.Add("Paciente");
            CbRol.SelectedIndex = 0;

        }
        private void Estado()
        {
            CbEstado.Items.Clear();
            CbEstado.Items.Add("Selecione el estado");
            CbEstado.Items.Add("Activo");
            CbEstado.Items.Add("Inactivo");
            CbEstado.Items.Add("Pendiente");
            CbEstado.Items.Add("Cancelado");
            CbEstado.Items.Add("Finalizado");
            CbEstado.Items.Add("En espera");
            CbEstado.Items.Add("En proceso");
            CbEstado.Items.Add("No asistio");
            CbEstado.Items.Add("Reprogramado");
            CbEstado.Items.Add("Rechazado");
         
            CbEstado.SelectedIndex = 0;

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
        


        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            //// Disminuir el paso actual
            //pasoActual--;

      
            //// Mostrar el panel correspondiente
            //switch (pasoActual)
            //{
            //    case 0:
            //        PanelRegistro.Visible = true;
            //        break;

            //    case 1:
            //        P2.Visible = false;
            //        panelArchivos.Visible = false;
            //        Ralla2.Visible = false;
            //        break;
               
            //    case 2:
            //        P3.Visible = false;
            //        DatosCiente.Visible = false;
            //        break;

            //  default:
            //        pasoActual = 0;
            //        validarPanel();
            //        break;
            //}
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

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label35_Click(object sender, EventArgs e)
        {

        }

        private void P3_Click(object sender, EventArgs e)
        {

        }

        private void btnsiguiente2_Click(object sender, EventArgs e)
        {
            pasoActual++;

            
            if (pasoActual > 3)
                pasoActual = 3;

           
            switch (pasoActual)
            {
                case 0:
                    PanelRegistro.Visible = true;
                    break;

                case 1:
                              

                    // Mostrar p1
                    P1.Visible = true;
                    break;

                case 2:

                    nuevoRegistro.Nacionalidad = TxtNacionalidad.Text;
                    nuevoRegistro.Ciudad = TxtCiudad.Text;
                    nuevoRegistro.EstadoCivil = TxtEstadoCivil.Text;
                    nuevoRegistro.Estado = CbEstado.Text;
                    nuevoRegistro.Rol = CbRol.Text;
                    nuevoRegistro.Alergias = TxtAlergias.Text;
                    nuevoRegistro.EnfermedadesCronicas = TxtEnfermedadesCronicas.Text;
                    nuevoRegistro.Medicamentos = TxtMedicamento.Text;
                    nuevoRegistro.Peso = TxtPeso.Text;
                    nuevoRegistro.Estatura = TxtEstatura.Text;
                    nuevoRegistro.FechaRegistro = DtFechaRegistro.Value;
                    nuevoRegistro.FechaNacimiento = DtFechanacimiento.Value.ToString("yyyy-MM-dd");

                    Ralla2.BackColor = Color.Green;
                    Ralla2.Visible = true;
                    
                    P3.Visible = true;
                    
                    panelArchivos.Visible = true;

                    break;

               
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
           
            

        }

        private void btnAnterior2_Click(object sender, EventArgs e)
        {
         
                pasoActual--;

            if (pasoActual < 0)
                pasoActual = 0;

            Ralla2.Visible = false;
            P3.Visible = false;

            switch (pasoActual)
            {
                case 0:

                    panelArchivos.Visible = false;
                    break;
              
            }
        }

        private void btnAnterior1_Click(object sender, EventArgs e)
        {
       
            pasoActual--;

            if (pasoActual < 0)
                pasoActual = 0;

            
            P2.Visible = false;
            Ralla1.Visible = false;
            switch (pasoActual)
            {
                case 0:
                    PanelRegistro2.Visible = false;
                  
                   
               
                    break;

              
            }
        }

        private void btnAnterior3_Click(object sender, EventArgs e)
        {
            pasoActual--;

            if (pasoActual < 0)
                pasoActual = 0;


            P4.Visible = false;
            Ralla3.Visible = false;
            switch (pasoActual)
            {
                case 0:
                    DatosCiente.Visible = false;

                 

                    break;


            }
        }
    }
}
