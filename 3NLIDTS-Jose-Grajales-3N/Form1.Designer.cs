namespace _3NLIDTS_Jose_Grajales_3N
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
            this.lbnombre = new System.Windows.Forms.Label();
            this.lbaceptar = new System.Windows.Forms.Label();
            this.lbborrar = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbnombre
            // 
            this.lbnombre.AutoSize = true;
            this.lbnombre.Location = new System.Drawing.Point(221, 49);
            this.lbnombre.Name = "lbnombre";
            this.lbnombre.Size = new System.Drawing.Size(88, 16);
            this.lbnombre.TabIndex = 0;
            this.lbnombre.Text = "Mi nombre es";
            this.lbnombre.Click += new System.EventHandler(this.label1_Click);
            // 
            // lbaceptar
            // 
            this.lbaceptar.AutoSize = true;
            this.lbaceptar.Location = new System.Drawing.Point(221, 131);
            this.lbaceptar.Name = "lbaceptar";
            this.lbaceptar.Size = new System.Drawing.Size(71, 16);
            this.lbaceptar.TabIndex = 1;
            this.lbaceptar.Text = "ACEPTAR";
            this.lbaceptar.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // lbborrar
            // 
            this.lbborrar.AutoSize = true;
            this.lbborrar.Location = new System.Drawing.Point(403, 131);
            this.lbborrar.Name = "lbborrar";
            this.lbborrar.Size = new System.Drawing.Size(65, 16);
            this.lbborrar.TabIndex = 2;
            this.lbborrar.Text = "BORRAR";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Location = new System.Drawing.Point(336, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(231, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "JOSE MARIA GRAJALES MORALES ";
            this.label1.Click += new System.EventHandler(this.label1_Click_2);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbborrar);
            this.Controls.Add(this.lbaceptar);
            this.Controls.Add(this.lbnombre);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbnombre;
        private System.Windows.Forms.Label lbaceptar;
        private System.Windows.Forms.Label lbborrar;
        private System.Windows.Forms.Label label1;
    }
}

