namespace BOOKSTAR
{
    partial class FormAdmin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAdmin));
            panel1 = new Panel();
            btnConsultar = new Button();
            btnIngresar = new Button();
            lblTitulo = new Label();
            pbRegresar = new PictureBox();
            panel2 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbRegresar).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnConsultar);
            panel1.Controls.Add(btnIngresar);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(629, 501);
            panel1.TabIndex = 0;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = Color.RoyalBlue;
            btnConsultar.Cursor = Cursors.Hand;
            btnConsultar.FlatAppearance.BorderColor = Color.White;
            btnConsultar.FlatStyle = FlatStyle.Flat;
            btnConsultar.Font = new Font("Segoe UI Emoji", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultar.ForeColor = Color.White;
            btnConsultar.Location = new Point(344, 166);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(258, 212);
            btnConsultar.TabIndex = 0;
            btnConsultar.Text = "Consultas";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.RoyalBlue;
            btnIngresar.Cursor = Cursors.Hand;
            btnIngresar.FlatAppearance.BorderColor = Color.White;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.Font = new Font("Segoe UI Emoji", 15.75F, FontStyle.Bold);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Location = new Point(23, 165);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.RightToLeft = RightToLeft.No;
            btnIngresar.Size = new Size(258, 212);
            btnIngresar.TabIndex = 0;
            btnIngresar.Text = "Ingresar Libros";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(139, 39);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(347, 32);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "PANEL DE ADMINISTRACIÓN";
            // 
            // pbRegresar
            // 
            pbRegresar.BackgroundImage = Properties.Resources.SALIDA_PNG;
            pbRegresar.BackgroundImageLayout = ImageLayout.Zoom;
            pbRegresar.InitialImage = (Image)resources.GetObject("pbRegresar.InitialImage");
            pbRegresar.Location = new Point(555, 27);
            pbRegresar.Name = "pbRegresar";
            pbRegresar.Size = new Size(47, 44);
            pbRegresar.TabIndex = 2;
            pbRegresar.TabStop = false;
            pbRegresar.Click += pbRegresar_Click;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(lblTitulo);
            panel2.Controls.Add(pbRegresar);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(629, 100);
            panel2.TabIndex = 3;
            // 
            // FormAdmin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 0, 64);
            ClientSize = new Size(629, 501);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormAdmin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Panel de Administrador";
            Load += FormAdmin_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbRegresar).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnIngresar;
        private Button btnConsultar;
        private Label lblTitulo;
        private PictureBox pbRegresar;
        private Panel panel2;
    }
}