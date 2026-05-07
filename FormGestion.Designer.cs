namespace BOOKSTAR
{
    partial class FormGestion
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            Header = new Panel();
            label1 = new Label();
            tabControl1 = new TabControl();
            tbClientes = new TabPage();
            panelGrid = new Panel();
            dgvClientes = new DataGridView();
            pnlProgreso = new Panel();
            pbClientes = new ProgressBar();
            pnlBuscar = new Panel();
            txtBuscarCliente = new TextBox();
            btnBuscarCliente = new Button();
            label2 = new Label();
            tbLibros = new TabPage();
            dgvLibros = new DataGridView();
            panel1 = new Panel();
            txtBuscarLibro = new TextBox();
            btnBuscarLibro = new Button();
            label3 = new Label();
            panel3 = new Panel();
            pbLibros = new ProgressBar();
            tbModificar = new TabPage();
            tbEliminar = new TabPage();
            Header.SuspendLayout();
            tabControl1.SuspendLayout();
            tbClientes.SuspendLayout();
            panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            pnlProgreso.SuspendLayout();
            pnlBuscar.SuspendLayout();
            tbLibros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLibros).BeginInit();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // Header
            // 
            Header.BackColor = Color.FromArgb(42, 42, 64);
            Header.Controls.Add(label1);
            Header.Dock = DockStyle.Top;
            Header.Location = new Point(0, 0);
            Header.Name = "Header";
            Header.Size = new Size(830, 94);
            Header.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(292, 29);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(245, 30);
            label1.TabIndex = 1;
            label1.Text = "Contenido del Sistema";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tbClientes);
            tabControl1.Controls.Add(tbLibros);
            tabControl1.Controls.Add(tbModificar);
            tabControl1.Controls.Add(tbEliminar);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.ItemSize = new Size(183, 24);
            tabControl1.Location = new Point(0, 94);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(830, 567);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.TabIndex = 1;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tbClientes
            // 
            tbClientes.BackColor = Color.FromArgb(42, 42, 64);
            tbClientes.Controls.Add(panelGrid);
            tbClientes.Controls.Add(pnlProgreso);
            tbClientes.Controls.Add(pnlBuscar);
            tbClientes.Font = new Font("Segoe UI", 11F);
            tbClientes.Location = new Point(4, 28);
            tbClientes.Name = "tbClientes";
            tbClientes.Padding = new Padding(3);
            tbClientes.Size = new Size(822, 535);
            tbClientes.TabIndex = 0;
            tbClientes.Text = "Clientes";
            // 
            // panelGrid
            // 
            panelGrid.Controls.Add(dgvClientes);
            panelGrid.Dock = DockStyle.Fill;
            panelGrid.Location = new Point(3, 69);
            panelGrid.Name = "panelGrid";
            panelGrid.Size = new Size(816, 424);
            panelGrid.TabIndex = 2;
            // 
            // dgvClientes
            // 
            dgvClientes.BackgroundColor = Color.FromArgb(42, 42, 64);
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(74, 144, 217);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvClientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(58, 58, 84);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvClientes.DefaultCellStyle = dataGridViewCellStyle2;
            dgvClientes.Dock = DockStyle.Fill;
            dgvClientes.EnableHeadersVisualStyles = false;
            dgvClientes.GridColor = Color.FromArgb(74, 74, 100);
            dgvClientes.Location = new Point(0, 0);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Size = new Size(816, 424);
            dgvClientes.TabIndex = 0;
            // 
            // pnlProgreso
            // 
            pnlProgreso.Controls.Add(pbClientes);
            pnlProgreso.Dock = DockStyle.Bottom;
            pnlProgreso.Location = new Point(3, 493);
            pnlProgreso.Name = "pnlProgreso";
            pnlProgreso.Size = new Size(816, 39);
            pnlProgreso.TabIndex = 1;
            // 
            // pbClientes
            // 
            pbClientes.Dock = DockStyle.Bottom;
            pbClientes.ForeColor = Color.FromArgb(74, 144, 217);
            pbClientes.Location = new Point(0, 22);
            pbClientes.MarqueeAnimationSpeed = 30;
            pbClientes.Name = "pbClientes";
            pbClientes.Size = new Size(816, 17);
            pbClientes.Style = ProgressBarStyle.Marquee;
            pbClientes.TabIndex = 1;
            pbClientes.Visible = false;
            // 
            // pnlBuscar
            // 
            pnlBuscar.Controls.Add(txtBuscarCliente);
            pnlBuscar.Controls.Add(btnBuscarCliente);
            pnlBuscar.Controls.Add(label2);
            pnlBuscar.Dock = DockStyle.Top;
            pnlBuscar.Location = new Point(3, 3);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Size = new Size(816, 66);
            pnlBuscar.TabIndex = 0;
            // 
            // txtBuscarCliente
            // 
            txtBuscarCliente.BackColor = Color.FromArgb(58, 58, 84);
            txtBuscarCliente.Font = new Font("Segoe UI", 12F);
            txtBuscarCliente.ForeColor = Color.White;
            txtBuscarCliente.Location = new Point(109, 21);
            txtBuscarCliente.Name = "txtBuscarCliente";
            txtBuscarCliente.Size = new Size(536, 29);
            txtBuscarCliente.TabIndex = 2;
            // 
            // btnBuscarCliente
            // 
            btnBuscarCliente.BackColor = Color.FromArgb(46, 134, 193);
            btnBuscarCliente.FlatStyle = FlatStyle.Flat;
            btnBuscarCliente.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscarCliente.ForeColor = Color.White;
            btnBuscarCliente.Location = new Point(677, 20);
            btnBuscarCliente.Name = "btnBuscarCliente";
            btnBuscarCliente.Size = new Size(109, 31);
            btnBuscarCliente.TabIndex = 1;
            btnBuscarCliente.Text = "Buscar";
            btnBuscarCliente.UseVisualStyleBackColor = false;
            btnBuscarCliente.Click += btnBuscarCliente_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(5, 19);
            label2.Name = "label2";
            label2.Size = new Size(98, 32);
            label2.TabIndex = 0;
            label2.Text = "Buscar:";
            // 
            // tbLibros
            // 
            tbLibros.BackColor = Color.FromArgb(42, 42, 64);
            tbLibros.Controls.Add(dgvLibros);
            tbLibros.Controls.Add(panel1);
            tbLibros.Controls.Add(panel3);
            tbLibros.Font = new Font("Segoe UI", 11F);
            tbLibros.Location = new Point(4, 28);
            tbLibros.Name = "tbLibros";
            tbLibros.Padding = new Padding(3);
            tbLibros.Size = new Size(822, 535);
            tbLibros.TabIndex = 1;
            tbLibros.Text = "Libros";
            // 
            // dgvLibros
            // 
            dgvLibros.BackgroundColor = Color.FromArgb(42, 42, 64);
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(74, 144, 217);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 11F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvLibros.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvLibros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(58, 58, 84);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 11F);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvLibros.DefaultCellStyle = dataGridViewCellStyle4;
            dgvLibros.Dock = DockStyle.Fill;
            dgvLibros.EnableHeadersVisualStyles = false;
            dgvLibros.GridColor = Color.FromArgb(74, 74, 100);
            dgvLibros.Location = new Point(3, 69);
            dgvLibros.Name = "dgvLibros";
            dgvLibros.Size = new Size(816, 424);
            dgvLibros.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtBuscarLibro);
            panel1.Controls.Add(btnBuscarLibro);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(816, 66);
            panel1.TabIndex = 4;
            // 
            // txtBuscarLibro
            // 
            txtBuscarLibro.BackColor = Color.FromArgb(58, 58, 84);
            txtBuscarLibro.Font = new Font("Segoe UI", 12F);
            txtBuscarLibro.ForeColor = Color.White;
            txtBuscarLibro.Location = new Point(109, 21);
            txtBuscarLibro.Name = "txtBuscarLibro";
            txtBuscarLibro.Size = new Size(536, 29);
            txtBuscarLibro.TabIndex = 2;
            // 
            // btnBuscarLibro
            // 
            btnBuscarLibro.BackColor = Color.FromArgb(46, 134, 193);
            btnBuscarLibro.FlatStyle = FlatStyle.Flat;
            btnBuscarLibro.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscarLibro.ForeColor = Color.White;
            btnBuscarLibro.Location = new Point(677, 20);
            btnBuscarLibro.Name = "btnBuscarLibro";
            btnBuscarLibro.Size = new Size(109, 31);
            btnBuscarLibro.TabIndex = 1;
            btnBuscarLibro.Text = "Buscar";
            btnBuscarLibro.UseVisualStyleBackColor = false;
            btnBuscarLibro.Click += btnBuscarLibro_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(5, 19);
            label3.Name = "label3";
            label3.Size = new Size(98, 32);
            label3.TabIndex = 0;
            label3.Text = "Buscar:";
            // 
            // panel3
            // 
            panel3.Controls.Add(pbLibros);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(3, 493);
            panel3.Name = "panel3";
            panel3.Size = new Size(816, 39);
            panel3.TabIndex = 2;
            // 
            // pbLibros
            // 
            pbLibros.Dock = DockStyle.Bottom;
            pbLibros.ForeColor = Color.FromArgb(74, 144, 217);
            pbLibros.Location = new Point(0, 22);
            pbLibros.MarqueeAnimationSpeed = 30;
            pbLibros.Name = "pbLibros";
            pbLibros.Size = new Size(816, 17);
            pbLibros.Style = ProgressBarStyle.Marquee;
            pbLibros.TabIndex = 1;
            pbLibros.Visible = false;
            // 
            // tbModificar
            // 
            tbModificar.BackColor = Color.FromArgb(42, 42, 64);
            tbModificar.Font = new Font("Segoe UI", 11F);
            tbModificar.Location = new Point(4, 28);
            tbModificar.Name = "tbModificar";
            tbModificar.Size = new Size(822, 535);
            tbModificar.TabIndex = 2;
            tbModificar.Text = "Modificar";
            // 
            // tbEliminar
            // 
            tbEliminar.BackColor = Color.FromArgb(42, 42, 64);
            tbEliminar.Font = new Font("Segoe UI", 11F);
            tbEliminar.Location = new Point(4, 28);
            tbEliminar.Name = "tbEliminar";
            tbEliminar.Size = new Size(822, 535);
            tbEliminar.TabIndex = 3;
            tbEliminar.Text = "Eliminar";
            // 
            // FormGestion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 47);
            ClientSize = new Size(830, 661);
            Controls.Add(tabControl1);
            Controls.Add(Header);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormGestion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormGestion";
            Load += FormGestion_Load;
            Header.ResumeLayout(false);
            Header.PerformLayout();
            tabControl1.ResumeLayout(false);
            tbClientes.ResumeLayout(false);
            panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            pnlProgreso.ResumeLayout(false);
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            tbLibros.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLibros).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel Header;
        private Label label1;
        private TabControl tabControl1;
        private TabPage tbClientes;
        private TabPage tbLibros;
        private TabPage tbModificar;
        private TabPage tbEliminar;
        private Panel panel2;
        private Panel panelGrid;
        private Panel pnlProgreso;
        private DataGridView dgvClientes;
        private ProgressBar pbClientes;
        private Panel panel3;
        private ProgressBar pbLibros;
        private Panel pnlBuscar;
        private TextBox txtBuscarCliente;
        private Button btnBuscarCliente;
        private Label label2;
        private Panel panel1;
        private TextBox txtBuscarLibro;
        private Button btnBuscarLibro;
        private Label label3;
        private DataGridView dgvLibros;
    }
}