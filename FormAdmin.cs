using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace BOOKSTAR
{
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
        }
        private void RedondearBoton(Button btn) //metodo para redondear botones
        {
            GraphicsPath path = new GraphicsPath();
            int radio = 20;

            path.AddArc(0, 0, radio, radio, 180, 90);
            path.AddArc(btn.Width - radio, 0, radio, radio, 270, 90);
            path.AddArc(btn.Width - radio, btn.Height - radio, radio, radio, 0, 90);
            path.AddArc(0, btn.Height - radio, radio, radio, 90, 90);
            path.CloseAllFigures();

            btn.Region = new Region(path);
        }
        private void FormAdmin_Load(object sender, EventArgs e)
        {
            RedondearBoton(btnIngresar);
            RedondearBoton(btnConsultar);
        }

        private void pbRegresar_Click(object sender, EventArgs e)
        {
            FormularioLogin login = new FormularioLogin();
            login.Show();
            this.Close();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            FormIngresarLibro form = new FormIngresarLibro();
            form.Show();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            FormGestion form = new FormGestion();
            form.Show();
            this.Hide();
        }
    }
}
