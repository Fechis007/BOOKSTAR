namespace BOOKSTAR
{
    partial class FormIngresarLibro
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
            panel1 = new Panel();
            txtPaginas = new TextBox();
            txtEditorial = new TextBox();
            cmbCategoria = new ComboBox();
            cmbAutor = new ComboBox();
            txtTitulo = new TextBox();
            btnGuardarLibro = new Button();
            chkDisponible = new CheckBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(txtPaginas);
            panel1.Controls.Add(txtEditorial);
            panel1.Controls.Add(cmbCategoria);
            panel1.Controls.Add(cmbAutor);
            panel1.Controls.Add(txtTitulo);
            panel1.Controls.Add(btnGuardarLibro);
            panel1.Controls.Add(chkDisponible);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(364, 465);
            panel1.TabIndex = 0;
            // 
            // txtPaginas
            // 
            txtPaginas.BackColor = SystemColors.MenuBar;
            txtPaginas.BorderStyle = BorderStyle.FixedSingle;
            txtPaginas.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPaginas.Location = new Point(19, 318);
            txtPaginas.Name = "txtPaginas";
            txtPaginas.Size = new Size(74, 27);
            txtPaginas.TabIndex = 12;
            // 
            // txtEditorial
            // 
            txtEditorial.BackColor = SystemColors.MenuBar;
            txtEditorial.BorderStyle = BorderStyle.FixedSingle;
            txtEditorial.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEditorial.Location = new Point(19, 260);
            txtEditorial.Name = "txtEditorial";
            txtEditorial.Size = new Size(316, 27);
            txtEditorial.TabIndex = 11;
            // 
            // cmbCategoria
            // 
            cmbCategoria.BackColor = SystemColors.MenuBar;
            cmbCategoria.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(19, 201);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(316, 28);
            cmbCategoria.TabIndex = 10;
            // 
            // cmbAutor
            // 
            cmbAutor.BackColor = SystemColors.MenuBar;
            cmbAutor.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbAutor.FormattingEnabled = true;
            cmbAutor.Location = new Point(19, 138);
            cmbAutor.Name = "cmbAutor";
            cmbAutor.Size = new Size(316, 28);
            cmbAutor.TabIndex = 9;
            // 
            // txtTitulo
            // 
            txtTitulo.BackColor = SystemColors.MenuBar;
            txtTitulo.BorderStyle = BorderStyle.FixedSingle;
            txtTitulo.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTitulo.Location = new Point(19, 80);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(316, 27);
            txtTitulo.TabIndex = 8;
            // 
            // btnGuardarLibro
            // 
            btnGuardarLibro.Dock = DockStyle.Bottom;
            btnGuardarLibro.FlatStyle = FlatStyle.Flat;
            btnGuardarLibro.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardarLibro.ForeColor = Color.White;
            btnGuardarLibro.Location = new Point(0, 425);
            btnGuardarLibro.Name = "btnGuardarLibro";
            btnGuardarLibro.Size = new Size(364, 40);
            btnGuardarLibro.TabIndex = 7;
            btnGuardarLibro.Text = "Guardar";
            btnGuardarLibro.UseVisualStyleBackColor = true;
            btnGuardarLibro.Click += btnGuardarLibro_Click;
            // 
            // chkDisponible
            // 
            chkDisponible.AutoSize = true;
            chkDisponible.Checked = true;
            chkDisponible.CheckState = CheckState.Checked;
            chkDisponible.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkDisponible.Location = new Point(10, 366);
            chkDisponible.Name = "chkDisponible";
            chkDisponible.Size = new Size(101, 24);
            chkDisponible.TabIndex = 6;
            chkDisponible.Text = "Disponible";
            chkDisponible.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            label6.Location = new Point(10, 290);
            label6.Name = "label6";
            label6.Size = new Size(77, 25);
            label6.TabIndex = 5;
            label6.Text = "Páginas";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            label5.Location = new Point(10, 232);
            label5.Name = "label5";
            label5.Size = new Size(83, 25);
            label5.TabIndex = 4;
            label5.Text = "Editorial";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            label4.Location = new Point(10, 173);
            label4.Name = "label4";
            label4.Size = new Size(95, 25);
            label4.TabIndex = 3;
            label4.Text = "Categoría";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            label3.Location = new Point(10, 110);
            label3.Name = "label3";
            label3.Size = new Size(61, 25);
            label3.TabIndex = 2;
            label3.Text = "Autor";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            label2.Location = new Point(10, 52);
            label2.Name = "label2";
            label2.Size = new Size(61, 25);
            label2.TabIndex = 1;
            label2.Text = "Titulo";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(79, 12);
            label1.Name = "label1";
            label1.Size = new Size(209, 32);
            label1.TabIndex = 0;
            label1.Text = "INGRESAR LIBRO";
            // 
            // FormIngresarLibro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Navy;
            ClientSize = new Size(388, 487);
            Controls.Add(panel1);
            Name = "FormIngresarLibro";
            Text = "Ingresar Libros";
            Load += FormIngresarLibro_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtTitulo;
        private Button btnGuardarLibro;
        private CheckBox chkDisponible;
        private Label label6;
        private Label label5;
        private Label label4;
        private ComboBox cmbCategoria;
        private ComboBox cmbAutor;
        private TextBox txtPaginas;
        private TextBox txtEditorial;
    }
}