namespace BOOKSTAR
{
    partial class FormRegistro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRegistro));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            txtConfirmaContra = new TextBox();
            btnRegistrate = new Button();
            txtContrasena = new TextBox();
            txtNombre = new TextBox();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(txtConfirmaContra);
            panel1.Controls.Add(btnRegistrate);
            panel1.Controls.Add(txtContrasena);
            panel1.Controls.Add(txtNombre);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(16, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(360, 430);
            panel1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.SALIDA_PNG;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(297, 368);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(49, 46);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // txtConfirmaContra
            // 
            txtConfirmaContra.BackColor = SystemColors.MenuBar;
            txtConfirmaContra.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtConfirmaContra.Location = new Point(59, 229);
            txtConfirmaContra.Multiline = true;
            txtConfirmaContra.Name = "txtConfirmaContra";
            txtConfirmaContra.PasswordChar = '*';
            txtConfirmaContra.PlaceholderText = "Confirma tu contraseña";
            txtConfirmaContra.Size = new Size(241, 33);
            txtConfirmaContra.TabIndex = 6;
            txtConfirmaContra.TextAlign = HorizontalAlignment.Center;
            // 
            // btnRegistrate
            // 
            btnRegistrate.FlatStyle = FlatStyle.System;
            btnRegistrate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrate.Location = new Point(108, 293);
            btnRegistrate.Name = "btnRegistrate";
            btnRegistrate.Size = new Size(147, 35);
            btnRegistrate.TabIndex = 5;
            btnRegistrate.Text = "Ingresar";
            btnRegistrate.UseVisualStyleBackColor = true;
            btnRegistrate.Click += btnRegistrate_Click;
            // 
            // txtContrasena
            // 
            txtContrasena.BackColor = SystemColors.MenuBar;
            txtContrasena.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtContrasena.Location = new Point(59, 172);
            txtContrasena.Multiline = true;
            txtContrasena.Name = "txtContrasena";
            txtContrasena.PasswordChar = '*';
            txtContrasena.PlaceholderText = "Contraseña";
            txtContrasena.Size = new Size(241, 33);
            txtContrasena.TabIndex = 2;
            txtContrasena.TextAlign = HorizontalAlignment.Center;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.MenuBar;
            txtNombre.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNombre.Location = new Point(59, 117);
            txtNombre.Multiline = true;
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "Nombre de usuario";
            txtNombre.Size = new Size(241, 33);
            txtNombre.TabIndex = 1;
            txtNombre.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Window;
            label1.Location = new Point(106, 42);
            label1.Name = "label1";
            label1.Size = new Size(149, 37);
            label1.TabIndex = 0;
            label1.Text = "Registrate";
            // 
            // FormRegistro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 0, 64);
            ClientSize = new Size(388, 461);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormRegistro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registrate";
            Shown += FormRegistro_Shown;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnRegistrate;
        private TextBox txtContrasena;
        private TextBox txtNombre;
        private Label label1;
        private TextBox txtConfirmaContra;
        private PictureBox pictureBox1;
    }
}