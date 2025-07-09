namespace SistemaSalud
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.PanelAgendaCitas = new System.Windows.Forms.Panel();
            this.tipoDocumento1 = new SistemaSalud.Controles.TipoDocumento();
            this.label18 = new System.Windows.Forms.Label();
            this.TxtObservacion = new System.Windows.Forms.TextBox();
            this.dtpFechaCita = new System.Windows.Forms.DateTimePicker();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.horarios1 = new SistemaSalud.Controles.Horarios();
            this.TxtTelefono = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.TxtApellidos = new System.Windows.Forms.TextBox();
            this.TxtDocumento = new System.Windows.Forms.TextBox();
            this.TxtMotivoCita = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TxtNombres = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.PanelExportarDatos = new System.Windows.Forms.Panel();
            this.Siguente = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.button3 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.PanelAgendaCitas.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // PanelAgendaCitas
            // 
            this.PanelAgendaCitas.Controls.Add(this.tipoDocumento1);
            this.PanelAgendaCitas.Controls.Add(this.label18);
            this.PanelAgendaCitas.Controls.Add(this.TxtObservacion);
            this.PanelAgendaCitas.Controls.Add(this.dtpFechaCita);
            this.PanelAgendaCitas.Controls.Add(this.label17);
            this.PanelAgendaCitas.Controls.Add(this.label16);
            this.PanelAgendaCitas.Controls.Add(this.horarios1);
            this.PanelAgendaCitas.Controls.Add(this.TxtTelefono);
            this.PanelAgendaCitas.Controls.Add(this.label7);
            this.PanelAgendaCitas.Controls.Add(this.label6);
            this.PanelAgendaCitas.Controls.Add(this.TxtApellidos);
            this.PanelAgendaCitas.Controls.Add(this.TxtDocumento);
            this.PanelAgendaCitas.Controls.Add(this.TxtMotivoCita);
            this.PanelAgendaCitas.Controls.Add(this.label5);
            this.PanelAgendaCitas.Controls.Add(this.label4);
            this.PanelAgendaCitas.Controls.Add(this.label3);
            this.PanelAgendaCitas.Controls.Add(this.label2);
            this.PanelAgendaCitas.Controls.Add(this.TxtNombres);
            this.PanelAgendaCitas.Controls.Add(this.label1);
            this.PanelAgendaCitas.Controls.Add(this.button1);
            this.PanelAgendaCitas.Controls.Add(this.groupBox1);
            this.PanelAgendaCitas.Location = new System.Drawing.Point(695, 79);
            this.PanelAgendaCitas.Name = "PanelAgendaCitas";
            this.PanelAgendaCitas.Size = new System.Drawing.Size(532, 475);
            this.PanelAgendaCitas.TabIndex = 2;
            this.PanelAgendaCitas.Visible = false;
            this.PanelAgendaCitas.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelAgendaMédica_Paint);
            // 
            // tipoDocumento1
            // 
            this.tipoDocumento1.Location = new System.Drawing.Point(248, 193);
            this.tipoDocumento1.Name = "tipoDocumento1";
            this.tipoDocumento1.Size = new System.Drawing.Size(165, 31);
            this.tipoDocumento1.TabIndex = 24;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(161, 7);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(113, 13);
            this.label18.TabIndex = 23;
            this.label18.Text = "Programacion de Citas";
            // 
            // TxtObservacion
            // 
            this.TxtObservacion.Location = new System.Drawing.Point(59, 326);
            this.TxtObservacion.Multiline = true;
            this.TxtObservacion.Name = "TxtObservacion";
            this.TxtObservacion.Size = new System.Drawing.Size(357, 68);
            this.TxtObservacion.TabIndex = 22;
            // 
            // dtpFechaCita
            // 
            this.dtpFechaCita.Location = new System.Drawing.Point(251, 268);
            this.dtpFechaCita.Name = "dtpFechaCita";
            this.dtpFechaCita.Size = new System.Drawing.Size(165, 20);
            this.dtpFechaCita.TabIndex = 21;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(251, 252);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(37, 13);
            this.label17.TabIndex = 20;
            this.label17.Text = "Fecha";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(56, 308);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(67, 13);
            this.label16.TabIndex = 18;
            this.label16.Text = "Observacion";
            // 
            // horarios1
            // 
            this.horarios1.Location = new System.Drawing.Point(54, 265);
            this.horarios1.Name = "horarios1";
            this.horarios1.Size = new System.Drawing.Size(175, 31);
            this.horarios1.TabIndex = 16;
            // 
            // TxtTelefono
            // 
            this.TxtTelefono.Location = new System.Drawing.Point(251, 139);
            this.TxtTelefono.Name = "TxtTelefono";
            this.TxtTelefono.Size = new System.Drawing.Size(162, 20);
            this.TxtTelefono.TabIndex = 14;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(255, 124);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(49, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "Telefono";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(56, 120);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "Motivo Cita";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // TxtApellidos
            // 
            this.TxtApellidos.Location = new System.Drawing.Point(251, 63);
            this.TxtApellidos.Name = "TxtApellidos";
            this.TxtApellidos.Size = new System.Drawing.Size(165, 20);
            this.TxtApellidos.TabIndex = 11;
            // 
            // TxtDocumento
            // 
            this.TxtDocumento.Location = new System.Drawing.Point(54, 198);
            this.TxtDocumento.Name = "TxtDocumento";
            this.TxtDocumento.Size = new System.Drawing.Size(170, 20);
            this.TxtDocumento.TabIndex = 10;
            // 
            // TxtMotivoCita
            // 
            this.TxtMotivoCita.Location = new System.Drawing.Point(54, 138);
            this.TxtMotivoCita.Name = "TxtMotivoCita";
            this.TxtMotivoCita.Size = new System.Drawing.Size(170, 20);
            this.TxtMotivoCita.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(56, 47);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Nombres";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(254, 47);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Apellidos";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(61, 179);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Documento";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(254, 177);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Tipo Documento";
            // 
            // TxtNombres
            // 
            this.TxtNombres.Location = new System.Drawing.Point(54, 63);
            this.TxtNombres.Name = "TxtNombres";
            this.TxtNombres.Size = new System.Drawing.Size(170, 20);
            this.TxtNombres.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(61, 250);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Horarios";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(139, 404);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(156, 39);
            this.button1.TabIndex = 0;
            this.button1.Text = "Agendar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(26, 23);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(437, 435);
            this.groupBox1.TabIndex = 25;
            this.groupBox1.TabStop = false;
            // 
            // PanelExportarDatos
            // 
            this.PanelExportarDatos.Location = new System.Drawing.Point(847, 37);
            this.PanelExportarDatos.Name = "PanelExportarDatos";
            this.PanelExportarDatos.Size = new System.Drawing.Size(493, 469);
            this.PanelExportarDatos.TabIndex = 2;
            // 
            // Siguente
            // 
            this.Siguente.Location = new System.Drawing.Point(679, 351);
            this.Siguente.Name = "Siguente";
            this.Siguente.Size = new System.Drawing.Size(75, 23);
            this.Siguente.TabIndex = 18;
            this.Siguente.Text = "Siguiente";
            this.Siguente.UseVisualStyleBackColor = true;
            this.Siguente.Click += new System.EventHandler(this.button4_Click_1);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Navy;
            this.panel2.Controls.Add(this.label19);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1352, 28);
            this.panel2.TabIndex = 19;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Dock = System.Windows.Forms.DockStyle.Right;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.White;
            this.label19.Location = new System.Drawing.Point(1335, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(17, 20);
            this.label19.TabIndex = 30;
            this.label19.Text = "x";
            this.label19.Click += new System.EventHandler(this.label19_Click);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(286, 37);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(157, 18);
            this.label20.TabIndex = 27;
            this.label20.Text = "Hospital San Rafael";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Navy;
            this.panel3.Location = new System.Drawing.Point(43, 65);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(646, 3);
            this.panel3.TabIndex = 24;
            // 
            // button3
            // 
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Location = new System.Drawing.Point(710, 30);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(112, 35);
            this.button3.TabIndex = 28;
            this.button3.Text = "Datos";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // button7
            // 
            this.button7.FlatAppearance.BorderSize = 0;
            this.button7.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button7.Location = new System.Drawing.Point(199, 4);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(104, 37);
            this.button7.TabIndex = 27;
            this.button7.Text = "Citas Médicas";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // button6
            // 
            this.button6.FlatAppearance.BorderSize = 0;
            this.button6.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Location = new System.Drawing.Point(97, 4);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(96, 35);
            this.button6.TabIndex = 26;
            this.button6.Text = "Historial";
            this.button6.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            this.button5.FlatAppearance.BorderSize = 0;
            this.button5.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Location = new System.Drawing.Point(3, 3);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(88, 35);
            this.button5.TabIndex = 25;
            this.button5.Text = "Medicamentos";
            this.button5.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button5);
            this.panel1.Controls.Add(this.button6);
            this.panel1.Controls.Add(this.button7);
            this.panel1.Location = new System.Drawing.Point(43, 75);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(646, 479);
            this.panel1.TabIndex = 29;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1352, 576);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.PanelAgendaCitas);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.Siguente);
            this.Controls.Add(this.PanelExportarDatos);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.PanelAgendaCitas.ResumeLayout(false);
            this.PanelAgendaCitas.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel PanelAgendaCitas;
        private System.Windows.Forms.Panel PanelExportarDatos;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox TxtTelefono;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox TxtApellidos;
        private System.Windows.Forms.TextBox TxtDocumento;
        private System.Windows.Forms.TextBox TxtMotivoCita;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TxtNombres;
        private System.Windows.Forms.Label label1;
        private Controles.Horarios horarios1;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox TxtObservacion;
        private System.Windows.Forms.DateTimePicker dtpFechaCita;
        private System.Windows.Forms.Label label18;
        private Controles.TipoDocumento tipoDocumento1;
        private System.Windows.Forms.Button Siguente;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}

