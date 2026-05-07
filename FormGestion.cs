using BOOKSTAR.Clases;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BOOKSTAR
{
    public partial class FormGestion : Form
    {
        // instancias 
        private PestañaClientes pestañaClientes = new PestañaClientes();
        private PestañaLibros pestañaLibros = new PestañaLibros();
        private bool cargando = false;

        public FormGestion()
        {
            InitializeComponent();
        }

        private async void FormGestion_Load(object sender, EventArgs e)
        {
            await CargarClientes();
        }
        //PESTAÑA CLIENTES --------------------------------------------------------------
        private async Task CargarClientes(string filtro = "") //metodo para cargar los Clientes
        {
            pbClientes.Style = ProgressBarStyle.Marquee;
            pbClientes.Visible = true;

            DataTable dt = await pestañaClientes.ObtenerClientes(filtro);

            dgvClientes.DataSource = dt;

            if (dgvClientes.Columns.Count > 0)
            {
                // Ajuste automatico de columnas y filas
                dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvClientes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dgvClientes.Columns[dgvClientes.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                // El usuario puede seleccionar pero no modificar
                dgvClientes.AllowUserToAddRows = false;
                dgvClientes.AllowUserToDeleteRows = false;
            }
            pbClientes.Visible = false;
        }
        private async void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            await CargarClientes(txtBuscarCliente.Text.Trim());
        }

        //PESTAÑA LIBROS --------------------------------------------------------------
        private async Task CargarLibros(string filtro = "")
        {
            pbLibros.Style = ProgressBarStyle.Marquee;
            pbLibros.Visible = true;

            DataTable dt = await pestañaLibros.ObtenerLibros(filtro);

            dgvLibros.DataSource = dt;

            if (dgvLibros.Columns.Count > 0)
            {
                // Ajuste automatico de columnas y filas
                dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvLibros.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dgvLibros.Columns[dgvLibros.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                // El usuario puede seleccionar pero no modificar
                dgvLibros.AllowUserToAddRows = false;
                dgvLibros.AllowUserToDeleteRows = false;
            }
            pbLibros.Visible = false;
        }
        private async void btnBuscarLibro_Click(object sender, EventArgs e)
        {
            await CargarLibros(txtBuscarLibro.Text.Trim());
        }
        // ─── CAMBIO DE TAB ───────────────────────────────────────────
        private async void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargando) return;
            cargando = true;
            try
            {
                if (tabControl1.SelectedTab.Name == "tbClientes")
                    await CargarClientes();

                else if (tabControl1.SelectedTab.Name == "tbLibros")
                    await CargarLibros();
            }
            finally
            {
                cargando = false;
            }
        }
    }
}
