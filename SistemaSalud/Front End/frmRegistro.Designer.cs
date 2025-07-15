namespace SistemaSalud.Front_End
{
    partial class frmRegistro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRegistro));
            this.PanelRegistro = new System.Windows.Forms.Panel();
            this.panelArchivos = new System.Windows.Forms.Panel();
            this.DatosCiente = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.DtFecha = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.TxtApellidosEmergencia = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.TxtNombresEmergencia = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.CbParentescoContactoEmergencia = new System.Windows.Forms.TextBox();
            this.btnRegistro = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.TxtTelefonoContactoEmergencia = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btsiguinete2 = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.TxtRuta = new System.Windows.Forms.TextBox();
            this.TxtEstencion = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.TxtNombre = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.TxtDocumentoR = new System.Windows.Forms.TextBox();
            this.TxtEps = new System.Windows.Forms.TextBox();
            this.TxtTelefonoR = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.TxtDirecccionR = new System.Windows.Forms.TextBox();
            this.btnSiguiente1 = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.TxtApellido = new System.Windows.Forms.TextBox();
            this.TxtPassword = new System.Windows.Forms.TextBox();
            this.TxtEmail = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.CbGenero = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.Ralla1 = new System.Windows.Forms.Label();
            this.Ralla2 = new System.Windows.Forms.Label();
            this.LbRegistro = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label21 = new System.Windows.Forms.Label();
            this.imBotones = new System.Windows.Forms.ImageList(this.components);
            this.P1 = new System.Windows.Forms.Label();
            this.P2 = new System.Windows.Forms.Label();
            this.P3 = new System.Windows.Forms.Label();
            this.CbTipoSangre = new SistemaSalud.Controles.TipoSangre();
            this.tipoDocumento2 = new SistemaSalud.Controles.TipoDocumento();
            this.PanelRegistro.SuspendLayout();
            this.panelArchivos.SuspendLayout();
            this.DatosCiente.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // PanelRegistro
            // 
            this.PanelRegistro.Controls.Add(this.DatosCiente);
            this.PanelRegistro.Controls.Add(this.panelArchivos);
            this.PanelRegistro.Controls.Add(this.TxtNombre);
            this.PanelRegistro.Controls.Add(this.groupBox2);
            this.PanelRegistro.Location = new System.Drawing.Point(155, 98);
            this.PanelRegistro.Name = "PanelRegistro";
            this.PanelRegistro.Size = new System.Drawing.Size(619, 465);
            this.PanelRegistro.TabIndex = 17;
            this.PanelRegistro.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelRegistro_Paint);
            // 
            // panelArchivos
            // 
            this.panelArchivos.Controls.Add(this.button1);
            this.panelArchivos.Controls.Add(this.button3);
            this.panelArchivos.Controls.Add(this.btsiguinete2);
            this.panelArchivos.Controls.Add(this.groupBox3);
            this.panelArchivos.Location = new System.Drawing.Point(3, 3);
            this.panelArchivos.Name = "panelArchivos";
            this.panelArchivos.Size = new System.Drawing.Size(613, 461);
            this.panelArchivos.TabIndex = 20;
            this.panelArchivos.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // DatosCiente
            // 
            this.DatosCiente.Controls.Add(this.groupBox1);
            this.DatosCiente.Location = new System.Drawing.Point(6, 1);
            this.DatosCiente.Name = "DatosCiente";
            this.DatosCiente.Size = new System.Drawing.Size(607, 453);
            this.DatosCiente.TabIndex = 19;
            this.DatosCiente.Paint += new System.Windows.Forms.PaintEventHandler(this.panelArchivos_Paint);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.DtFecha);
            this.groupBox1.Controls.Add(this.CbTipoSangre);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.TxtApellidosEmergencia);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.TxtNombresEmergencia);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.CbParentescoContactoEmergencia);
            this.groupBox1.Controls.Add(this.btnRegistro);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.TxtTelefonoContactoEmergencia);
            this.groupBox1.Location = new System.Drawing.Point(47, 35);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(532, 400);
            this.groupBox1.TabIndex = 44;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(71, 318);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(170, 45);
            this.button2.TabIndex = 51;
            this.button2.Text = "Anterior";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // DtFecha
            // 
            this.DtFecha.Location = new System.Drawing.Point(35, 247);
            this.DtFecha.Name = "DtFecha";
            this.DtFecha.Size = new System.Drawing.Size(207, 20);
            this.DtFecha.TabIndex = 48;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(269, 227);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(23, 13);
            this.label4.TabIndex = 46;
            this.label4.Text = "RH";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(269, 68);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 13);
            this.label3.TabIndex = 45;
            this.label3.Text = "   Apellidos Emergencia ";
            // 
            // TxtApellidosEmergencia
            // 
            this.TxtApellidosEmergencia.Location = new System.Drawing.Point(272, 85);
            this.TxtApellidosEmergencia.Name = "TxtApellidosEmergencia";
            this.TxtApellidosEmergencia.Size = new System.Drawing.Size(238, 20);
            this.TxtApellidosEmergencia.TabIndex = 44;
            this.TxtApellidosEmergencia.TextChanged += new System.EventHandler(this.TxtApellidosEmergencia_TextChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(35, 231);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(79, 13);
            this.label16.TabIndex = 42;
            this.label16.Text = "Fecha Registro";
            this.label16.Click += new System.EventHandler(this.label16_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 13);
            this.label1.TabIndex = 32;
            this.label1.Text = "Nombre Emergencia";
            // 
            // TxtNombresEmergencia
            // 
            this.TxtNombresEmergencia.Location = new System.Drawing.Point(39, 82);
            this.TxtNombresEmergencia.Name = "TxtNombresEmergencia";
            this.TxtNombresEmergencia.Size = new System.Drawing.Size(204, 20);
            this.TxtNombresEmergencia.TabIndex = 31;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(267, 152);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 13);
            this.label2.TabIndex = 34;
            this.label2.Text = "Telefono Emergencia";
            // 
            // CbParentescoContactoEmergencia
            // 
            this.CbParentescoContactoEmergencia.Location = new System.Drawing.Point(35, 168);
            this.CbParentescoContactoEmergencia.Name = "CbParentescoContactoEmergencia";
            this.CbParentescoContactoEmergencia.Size = new System.Drawing.Size(206, 20);
            this.CbParentescoContactoEmergencia.TabIndex = 33;
            // 
            // btnRegistro
            // 
            this.btnRegistro.Location = new System.Drawing.Point(305, 318);
            this.btnRegistro.Name = "btnRegistro";
            this.btnRegistro.Size = new System.Drawing.Size(183, 51);
            this.btnRegistro.TabIndex = 0;
            this.btnRegistro.Text = "Registro";
            this.btnRegistro.UseVisualStyleBackColor = true;
            this.btnRegistro.Click += new System.EventHandler(this.button2_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(38, 147);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(120, 13);
            this.label6.TabIndex = 39;
            this.label6.Text = "Parentesco Emergencia";
            // 
            // TxtTelefonoContactoEmergencia
            // 
            this.TxtTelefonoContactoEmergencia.Location = new System.Drawing.Point(270, 168);
            this.TxtTelefonoContactoEmergencia.Name = "TxtTelefonoContactoEmergencia";
            this.TxtTelefonoContactoEmergencia.Size = new System.Drawing.Size(238, 20);
            this.TxtTelefonoContactoEmergencia.TabIndex = 35;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(50, 351);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(156, 39);
            this.button1.TabIndex = 50;
            this.button1.Text = "Anterior";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(227, 351);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(156, 39);
            this.button3.TabIndex = 45;
            this.button3.Text = "Cargar Arcivo";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btsiguinete2
            // 
            this.btsiguinete2.Location = new System.Drawing.Point(423, 350);
            this.btsiguinete2.Name = "btsiguinete2";
            this.btsiguinete2.Size = new System.Drawing.Size(140, 40);
            this.btsiguinete2.TabIndex = 31;
            this.btsiguinete2.Text = "Siguiente";
            this.btsiguinete2.UseVisualStyleBackColor = true;
            this.btsiguinete2.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.TxtRuta);
            this.groupBox3.Controls.Add(this.TxtEstencion);
            this.groupBox3.Controls.Add(this.label20);
            this.groupBox3.Controls.Add(this.label19);
            this.groupBox3.Location = new System.Drawing.Point(26, 88);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(503, 235);
            this.groupBox3.TabIndex = 49;
            this.groupBox3.TabStop = false;
            // 
            // TxtRuta
            // 
            this.TxtRuta.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TxtRuta.Location = new System.Drawing.Point(11, 121);
            this.TxtRuta.Multiline = true;
            this.TxtRuta.Name = "TxtRuta";
            this.TxtRuta.ReadOnly = true;
            this.TxtRuta.Size = new System.Drawing.Size(357, 84);
            this.TxtRuta.TabIndex = 46;
            // 
            // TxtEstencion
            // 
            this.TxtEstencion.Location = new System.Drawing.Point(37, 55);
            this.TxtEstencion.Name = "TxtEstencion";
            this.TxtEstencion.Size = new System.Drawing.Size(357, 20);
            this.TxtEstencion.TabIndex = 45;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(39, 97);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(30, 13);
            this.label20.TabIndex = 50;
            this.label20.Text = "Ruta";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(37, 39);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(43, 13);
            this.label19.TabIndex = 45;
            this.label19.Text = "Archivo";
            // 
            // TxtNombre
            // 
            this.TxtNombre.Location = new System.Drawing.Point(53, 80);
            this.TxtNombre.Name = "TxtNombre";
            this.TxtNombre.Size = new System.Drawing.Size(226, 20);
            this.TxtNombre.TabIndex = 3;
            this.TxtNombre.TextChanged += new System.EventHandler(this.TxtNombre_TextChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.TxtDocumentoR);
            this.groupBox2.Controls.Add(this.TxtEps);
            this.groupBox2.Controls.Add(this.TxtTelefonoR);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.TxtDirecccionR);
            this.groupBox2.Controls.Add(this.btnSiguiente1);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label25);
            this.groupBox2.Controls.Add(this.TxtApellido);
            this.groupBox2.Controls.Add(this.TxtPassword);
            this.groupBox2.Controls.Add(this.TxtEmail);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label24);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.CbGenero);
            this.groupBox2.Controls.Add(this.tipoDocumento2);
            this.groupBox2.Location = new System.Drawing.Point(30, 32);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(555, 411);
            this.groupBox2.TabIndex = 29;
            this.groupBox2.TabStop = false;
            // 
            // TxtDocumentoR
            // 
            this.TxtDocumentoR.Location = new System.Drawing.Point(24, 116);
            this.TxtDocumentoR.Name = "TxtDocumentoR";
            this.TxtDocumentoR.Size = new System.Drawing.Size(226, 20);
            this.TxtDocumentoR.TabIndex = 10;
            // 
            // TxtEps
            // 
            this.TxtEps.Location = new System.Drawing.Point(271, 310);
            this.TxtEps.Name = "TxtEps";
            this.TxtEps.Size = new System.Drawing.Size(240, 20);
            this.TxtEps.TabIndex = 40;
            // 
            // TxtTelefonoR
            // 
            this.TxtTelefonoR.Location = new System.Drawing.Point(26, 184);
            this.TxtTelefonoR.Name = "TxtTelefonoR";
            this.TxtTelefonoR.Size = new System.Drawing.Size(238, 20);
            this.TxtTelefonoR.TabIndex = 15;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(23, 95);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(56, 13);
            this.label12.TabIndex = 5;
            this.label12.Text = "Documeto";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(23, 27);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(49, 13);
            this.label10.TabIndex = 7;
            this.label10.Text = "Nombres";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(276, 291);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(25, 13);
            this.label5.TabIndex = 39;
            this.label5.Text = "Eps";
            // 
            // TxtDirecccionR
            // 
            this.TxtDirecccionR.Location = new System.Drawing.Point(280, 184);
            this.TxtDirecccionR.Name = "TxtDirecccionR";
            this.TxtDirecccionR.Size = new System.Drawing.Size(231, 20);
            this.TxtDirecccionR.TabIndex = 14;
            // 
            // btnSiguiente1
            // 
            this.btnSiguiente1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Blue;
            this.btnSiguiente1.Location = new System.Drawing.Point(193, 356);
            this.btnSiguiente1.Name = "btnSiguiente1";
            this.btnSiguiente1.Size = new System.Drawing.Size(200, 49);
            this.btnSiguiente1.TabIndex = 0;
            this.btnSiguiente1.Text = "Siguiente";
            this.btnSiguiente1.UseVisualStyleBackColor = true;
            this.btnSiguiente1.Click += new System.EventHandler(this.btnSiguiente_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(27, 166);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(49, 13);
            this.label14.TabIndex = 2;
            this.label14.Text = "Telefono";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(269, 166);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(52, 13);
            this.label8.TabIndex = 13;
            this.label8.Text = "Direccion";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(27, 289);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(61, 13);
            this.label25.TabIndex = 26;
            this.label25.Text = "Contraseña";
            // 
            // TxtApellido
            // 
            this.TxtApellido.Location = new System.Drawing.Point(271, 48);
            this.TxtApellido.Name = "TxtApellido";
            this.TxtApellido.Size = new System.Drawing.Size(240, 20);
            this.TxtApellido.TabIndex = 11;
            // 
            // TxtPassword
            // 
            this.TxtPassword.Location = new System.Drawing.Point(26, 308);
            this.TxtPassword.Name = "TxtPassword";
            this.TxtPassword.Size = new System.Drawing.Size(223, 20);
            this.TxtPassword.TabIndex = 26;
            // 
            // TxtEmail
            // 
            this.TxtEmail.Location = new System.Drawing.Point(271, 245);
            this.TxtEmail.Name = "TxtEmail";
            this.TxtEmail.Size = new System.Drawing.Size(240, 20);
            this.TxtEmail.TabIndex = 30;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(273, 27);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(49, 13);
            this.label11.TabIndex = 6;
            this.label11.Text = "Apellidos";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(269, 229);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(32, 13);
            this.label24.TabIndex = 30;
            this.label24.Text = "Email";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(29, 221);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(42, 13);
            this.label9.TabIndex = 12;
            this.label9.Text = "Genero";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(268, 98);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(80, 13);
            this.label13.TabIndex = 4;
            this.label13.Text = "Tipo Documeto";
            // 
            // CbGenero
            // 
            this.CbGenero.FormattingEnabled = true;
            this.CbGenero.Location = new System.Drawing.Point(23, 242);
            this.CbGenero.Name = "CbGenero";
            this.CbGenero.Size = new System.Drawing.Size(226, 21);
            this.CbGenero.TabIndex = 2;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label7.Location = new System.Drawing.Point(323, 57);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(321, 25);
            this.label7.TabIndex = 51;
            this.label7.Text = "Datos adicionaes del Usuario";
            this.label7.Visible = false;
            // 
            // Ralla1
            // 
            this.Ralla1.AutoSize = true;
            this.Ralla1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Ralla1.ForeColor = System.Drawing.Color.White;
            this.Ralla1.Location = new System.Drawing.Point(186, 58);
            this.Ralla1.Name = "Ralla1";
            this.Ralla1.Size = new System.Drawing.Size(28, 37);
            this.Ralla1.TabIndex = 23;
            this.Ralla1.Text = "-";
            // 
            // Ralla2
            // 
            this.Ralla2.AutoSize = true;
            this.Ralla2.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Ralla2.ForeColor = System.Drawing.Color.White;
            this.Ralla2.Location = new System.Drawing.Point(233, 58);
            this.Ralla2.Name = "Ralla2";
            this.Ralla2.Size = new System.Drawing.Size(28, 37);
            this.Ralla2.TabIndex = 28;
            this.Ralla2.Text = "-";
            // 
            // LbRegistro
            // 
            this.LbRegistro.AutoSize = true;
            this.LbRegistro.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbRegistro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.LbRegistro.Location = new System.Drawing.Point(389, 57);
            this.LbRegistro.Name = "LbRegistro";
            this.LbRegistro.Size = new System.Drawing.Size(188, 25);
            this.LbRegistro.TabIndex = 50;
            this.LbRegistro.Text = "Registro Usuario";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Navy;
            this.panel2.Controls.Add(this.label21);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(985, 40);
            this.panel2.TabIndex = 30;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Dock = System.Windows.Forms.DockStyle.Right;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.ForeColor = System.Drawing.Color.White;
            this.label21.Location = new System.Drawing.Point(968, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(17, 20);
            this.label21.TabIndex = 30;
            this.label21.Text = "x";
            this.label21.Click += new System.EventHandler(this.label21_Click);
            // 
            // imBotones
            // 
            this.imBotones.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imBotones.ImageStream")));
            this.imBotones.TransparentColor = System.Drawing.Color.Transparent;
            this.imBotones.Images.SetKeyName(0, "unoV.png");
            this.imBotones.Images.SetKeyName(1, "dosV.png");
            this.imBotones.Images.SetKeyName(2, "tresV.png");
            // 
            // P1
            // 
            this.P1.ImageIndex = 2;
            this.P1.ImageList = this.imBotones;
            this.P1.Location = new System.Drawing.Point(171, 62);
            this.P1.Name = "P1";
            this.P1.Size = new System.Drawing.Size(25, 32);
            this.P1.TabIndex = 56;
            // 
            // P2
            // 
            this.P2.ImageIndex = 2;
            this.P2.ImageList = this.imBotones;
            this.P2.Location = new System.Drawing.Point(205, 63);
            this.P2.Name = "P2";
            this.P2.Size = new System.Drawing.Size(35, 32);
            this.P2.TabIndex = 57;
            // 
            // P3
            // 
            this.P3.ImageIndex = 2;
            this.P3.ImageList = this.imBotones;
            this.P3.Location = new System.Drawing.Point(252, 62);
            this.P3.Name = "P3";
            this.P3.Size = new System.Drawing.Size(36, 34);
            this.P3.TabIndex = 58;
            // 
            // CbTipoSangre
            // 
            this.CbTipoSangre.Location = new System.Drawing.Point(264, 244);
            this.CbTipoSangre.Name = "CbTipoSangre";
            this.CbTipoSangre.Size = new System.Drawing.Size(238, 31);
            this.CbTipoSangre.TabIndex = 47;
            // 
            // tipoDocumento2
            // 
            this.tipoDocumento2.Location = new System.Drawing.Point(265, 116);
            this.tipoDocumento2.Name = "tipoDocumento2";
            this.tipoDocumento2.Size = new System.Drawing.Size(237, 31);
            this.tipoDocumento2.TabIndex = 1;
            // 
            // frmRegistro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(985, 589);
            this.Controls.Add(this.P3);
            this.Controls.Add(this.P2);
            this.Controls.Add(this.P1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.LbRegistro);
            this.Controls.Add(this.PanelRegistro);
            this.Controls.Add(this.Ralla1);
            this.Controls.Add(this.Ralla2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmRegistro";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmRegistro";
            this.Load += new System.EventHandler(this.frmRegistro_Load);
            this.PanelRegistro.ResumeLayout(false);
            this.PanelRegistro.PerformLayout();
            this.panelArchivos.ResumeLayout(false);
            this.DatosCiente.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel PanelRegistro;
        private System.Windows.Forms.TextBox TxtTelefonoR;
        private System.Windows.Forms.TextBox TxtDirecccionR;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox TxtApellido;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox TxtNombre;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox TxtPassword;
        private System.Windows.Forms.TextBox TxtEmail;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox CbGenero;
        private Controles.TipoDocumento tipoDocumento2;
        private System.Windows.Forms.Button btnRegistro;
        private System.Windows.Forms.Panel DatosCiente;
        private System.Windows.Forms.Button btnSiguiente1;
        private System.Windows.Forms.Label Ralla1;
        private System.Windows.Forms.Panel panelArchivos;
        private System.Windows.Forms.Button btsiguinete2;
        private System.Windows.Forms.TextBox TxtTelefonoContactoEmergencia;
        private System.Windows.Forms.TextBox CbParentescoContactoEmergencia;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TxtNombresEmergencia;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox TxtEps;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox TxtRuta;
        private System.Windows.Forms.TextBox TxtEstencion;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label Ralla2;
        private System.Windows.Forms.Label LbRegistro;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox TxtApellidosEmergencia;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TxtDocumentoR;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker DtFecha;
        private Controles.TipoSangre CbTipoSangre;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ImageList imBotones;
        private System.Windows.Forms.Label P1;
        private System.Windows.Forms.Label P2;
        private System.Windows.Forms.Label P3;
    }
}