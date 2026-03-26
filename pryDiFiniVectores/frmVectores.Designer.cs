namespace pryDiFiniVectores
{
    partial class frmVectores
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
            this.grpCargaDeDatos = new System.Windows.Forms.GroupBox();
            this.btnCargar = new System.Windows.Forms.Button();
            this.txtNombreApellido = new System.Windows.Forms.TextBox();
            this.lblNombreApellido = new System.Windows.Forms.Label();
            this.grpResultados = new System.Windows.Forms.GroupBox();
            this.lstResultados = new System.Windows.Forms.ListBox();
            this.btnFor = new System.Windows.Forms.Button();
            this.btnWhile = new System.Windows.Forms.Button();
            this.grpCargaDeDatos.SuspendLayout();
            this.grpResultados.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpCargaDeDatos
            // 
            this.grpCargaDeDatos.Controls.Add(this.btnCargar);
            this.grpCargaDeDatos.Controls.Add(this.txtNombreApellido);
            this.grpCargaDeDatos.Controls.Add(this.lblNombreApellido);
            this.grpCargaDeDatos.Location = new System.Drawing.Point(13, 12);
            this.grpCargaDeDatos.Name = "grpCargaDeDatos";
            this.grpCargaDeDatos.Size = new System.Drawing.Size(340, 109);
            this.grpCargaDeDatos.TabIndex = 0;
            this.grpCargaDeDatos.TabStop = false;
            this.grpCargaDeDatos.Text = "Carga de datos";
            // 
            // btnCargar
            // 
            this.btnCargar.Location = new System.Drawing.Point(192, 69);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(135, 23);
            this.btnCargar.TabIndex = 2;
            this.btnCargar.Text = "Cargar";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // txtNombreApellido
            // 
            this.txtNombreApellido.Location = new System.Drawing.Point(130, 25);
            this.txtNombreApellido.Name = "txtNombreApellido";
            this.txtNombreApellido.Size = new System.Drawing.Size(197, 20);
            this.txtNombreApellido.TabIndex = 1;
            this.txtNombreApellido.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNombreApellido_KeyPress);
            // 
            // lblNombreApellido
            // 
            this.lblNombreApellido.AutoSize = true;
            this.lblNombreApellido.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreApellido.Location = new System.Drawing.Point(6, 26);
            this.lblNombreApellido.Name = "lblNombreApellido";
            this.lblNombreApellido.Size = new System.Drawing.Size(118, 16);
            this.lblNombreApellido.TabIndex = 0;
            this.lblNombreApellido.Text = "Nombre y apellido";
            // 
            // grpResultados
            // 
            this.grpResultados.Controls.Add(this.lstResultados);
            this.grpResultados.Location = new System.Drawing.Point(13, 138);
            this.grpResultados.Name = "grpResultados";
            this.grpResultados.Size = new System.Drawing.Size(340, 208);
            this.grpResultados.TabIndex = 3;
            this.grpResultados.TabStop = false;
            this.grpResultados.Text = "Resultados";
            // 
            // lstResultados
            // 
            this.lstResultados.FormattingEnabled = true;
            this.lstResultados.Location = new System.Drawing.Point(9, 28);
            this.lstResultados.Name = "lstResultados";
            this.lstResultados.Size = new System.Drawing.Size(325, 173);
            this.lstResultados.TabIndex = 0;
            // 
            // btnFor
            // 
            this.btnFor.Location = new System.Drawing.Point(13, 352);
            this.btnFor.Name = "btnFor";
            this.btnFor.Size = new System.Drawing.Size(135, 23);
            this.btnFor.TabIndex = 2;
            this.btnFor.Text = "Listar con for";
            this.btnFor.UseVisualStyleBackColor = true;
            this.btnFor.Click += new System.EventHandler(this.btnFor_Click);
            // 
            // btnWhile
            // 
            this.btnWhile.Location = new System.Drawing.Point(218, 352);
            this.btnWhile.Name = "btnWhile";
            this.btnWhile.Size = new System.Drawing.Size(135, 23);
            this.btnWhile.TabIndex = 4;
            this.btnWhile.Text = "Listar con while";
            this.btnWhile.UseVisualStyleBackColor = true;
            this.btnWhile.Click += new System.EventHandler(this.btnWhile_Click);
            // 
            // frmVectores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(364, 391);
            this.Controls.Add(this.btnWhile);
            this.Controls.Add(this.btnFor);
            this.Controls.Add(this.grpResultados);
            this.Controls.Add(this.grpCargaDeDatos);
            this.Name = "frmVectores";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vectores";
            this.grpCargaDeDatos.ResumeLayout(false);
            this.grpCargaDeDatos.PerformLayout();
            this.grpResultados.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCargaDeDatos;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.TextBox txtNombreApellido;
        private System.Windows.Forms.Label lblNombreApellido;
        private System.Windows.Forms.GroupBox grpResultados;
        private System.Windows.Forms.ListBox lstResultados;
        private System.Windows.Forms.Button btnFor;
        private System.Windows.Forms.Button btnWhile;
    }
}

