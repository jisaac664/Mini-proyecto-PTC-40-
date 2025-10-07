namespace Vistas.Formularios
{
    partial class InicioSesion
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnIniciarSesion = new System.Windows.Forms.Button();
            this.txtContraseña = new System.Windows.Forms.TextBox();
            this.txtCorreo = new System.Windows.Forms.TextBox();
            this.lbContraseña = new System.Windows.Forms.Label();
            this.lbCorreo = new System.Windows.Forms.Label();
            this.pbCuenta = new System.Windows.Forms.PictureBox();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbCuenta)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MediumBlue;
            this.panel1.Location = new System.Drawing.Point(1, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(887, 71);
            this.panel1.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.MediumBlue;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(1, 636);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(887, 65);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnIniciarSesion);
            this.panel2.Controls.Add(this.txtContraseña);
            this.panel2.Controls.Add(this.txtCorreo);
            this.panel2.Controls.Add(this.lbContraseña);
            this.panel2.Controls.Add(this.lbCorreo);
            this.panel2.Controls.Add(this.pbCuenta);
            this.panel2.Location = new System.Drawing.Point(92, 85);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(704, 538);
            this.panel2.TabIndex = 2;
            // 
            // btnIniciarSesion
            // 
            this.btnIniciarSesion.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnIniciarSesion.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.btnIniciarSesion.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnIniciarSesion.Location = new System.Drawing.Point(240, 470);
            this.btnIniciarSesion.Name = "btnIniciarSesion";
            this.btnIniciarSesion.Size = new System.Drawing.Size(181, 62);
            this.btnIniciarSesion.TabIndex = 5;
            this.btnIniciarSesion.Text = "Iniciar Sesion";
            this.btnIniciarSesion.UseVisualStyleBackColor = false;
            this.btnIniciarSesion.Click += new System.EventHandler(this.btnIniciarSesion_Click);
            // 
            // txtContraseña
            // 
            this.txtContraseña.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.txtContraseña.Location = new System.Drawing.Point(156, 349);
            this.txtContraseña.Name = "txtContraseña";
            this.txtContraseña.Size = new System.Drawing.Size(351, 34);
            this.txtContraseña.TabIndex = 4;
            // 
            // txtCorreo
            // 
            this.txtCorreo.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.txtCorreo.Location = new System.Drawing.Point(156, 212);
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.Size = new System.Drawing.Size(351, 34);
            this.txtCorreo.TabIndex = 3;
            this.txtCorreo.TextChanged += new System.EventHandler(this.txtCorreo_TextChanged);
            // 
            // lbContraseña
            // 
            this.lbContraseña.AutoSize = true;
            this.lbContraseña.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.lbContraseña.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbContraseña.Location = new System.Drawing.Point(151, 317);
            this.lbContraseña.Name = "lbContraseña";
            this.lbContraseña.Size = new System.Drawing.Size(124, 27);
            this.lbContraseña.TabIndex = 2;
            this.lbContraseña.Text = "Contraseña:";
            // 
            // lbCorreo
            // 
            this.lbCorreo.AutoSize = true;
            this.lbCorreo.BackColor = System.Drawing.Color.CornflowerBlue;
            this.lbCorreo.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCorreo.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbCorreo.Location = new System.Drawing.Point(151, 182);
            this.lbCorreo.Name = "lbCorreo";
            this.lbCorreo.Size = new System.Drawing.Size(194, 27);
            this.lbCorreo.TabIndex = 1;
            this.lbCorreo.Text = "Correo electronico:";
            // 
            // pbCuenta
            // 
            this.pbCuenta.Image = global::Vistas.Properties.Resources.Inicio_sesion;
            this.pbCuenta.Location = new System.Drawing.Point(285, 60);
            this.pbCuenta.Name = "pbCuenta";
            this.pbCuenta.Size = new System.Drawing.Size(96, 85);
            this.pbCuenta.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbCuenta.TabIndex = 0;
            this.pbCuenta.TabStop = false;
            // 
            // InicioSesion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.CornflowerBlue;
            this.ClientSize = new System.Drawing.Size(888, 702);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.Name = "InicioSesion";
            this.Text = "Usuario";
            this.Load += new System.EventHandler(this.InicioSesion_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbCuenta)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pbCuenta;
        private System.Windows.Forms.Label lbContraseña;
        private System.Windows.Forms.Label lbCorreo;
        private System.Windows.Forms.TextBox txtContraseña;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.Button btnIniciarSesion;
    }
}