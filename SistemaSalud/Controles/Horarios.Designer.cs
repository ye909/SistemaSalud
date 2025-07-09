namespace SistemaSalud.Controles
{
    partial class Horarios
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

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.CbHorarios = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // CbHorarios
            // 
            this.CbHorarios.FormattingEnabled = true;
            this.CbHorarios.Location = new System.Drawing.Point(3, 3);
            this.CbHorarios.Name = "CbHorarios";
            this.CbHorarios.Size = new System.Drawing.Size(169, 21);
            this.CbHorarios.TabIndex = 0;
            // 
            // Horarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.CbHorarios);
            this.Name = "Horarios";
            this.Size = new System.Drawing.Size(175, 31);
            this.Load += new System.EventHandler(this.Horarios_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox CbHorarios;
    }
}
