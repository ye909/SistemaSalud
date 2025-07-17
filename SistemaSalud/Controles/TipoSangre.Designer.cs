namespace SistemaSalud.Controles
{
    partial class TipoSangre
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
            this.CbTipoSangre = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // CbTipoSangre
            // 
            this.CbTipoSangre.FormattingEnabled = true;
            this.CbTipoSangre.Location = new System.Drawing.Point(0, 3);
            this.CbTipoSangre.Name = "CbTipoSangre";
            this.CbTipoSangre.Size = new System.Drawing.Size(158, 21);
            this.CbTipoSangre.TabIndex = 0;
            this.CbTipoSangre.SelectedIndexChanged += new System.EventHandler(this.CbTipoSangre_SelectedIndexChanged);
            // 
            // TipoSangre
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.CbTipoSangre);
            this.Name = "TipoSangre";
            this.Size = new System.Drawing.Size(173, 27);
            this.Load += new System.EventHandler(this.TipoSangre_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox CbTipoSangre;
    }
}
