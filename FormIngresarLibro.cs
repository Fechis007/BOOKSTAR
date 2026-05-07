using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BOOKSTAR
{
    public partial class FormIngresarLibro : Form
    {
        public FormIngresarLibro()
        {
            InitializeComponent();
        }
        private void CargarAutores() //cargamos los autores desde la BD
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                string query = "SELECT Id_Autor, Nombre FROM Autores";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbAutor.DataSource = dt;
                cmbAutor.DisplayMember = "Nombre";
                cmbAutor.ValueMember = "Id_Autor";
                cmbAutor.SelectedIndex = -1; // que no seleccione ninguno al inicio
            }
        }
        private void CargarCategorias() //cargamos las categorias desde la BD
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                string query = "SELECT Id_Categoria, Nombre FROM Categorias";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt); //mostramos en el combobox

                cmbCategoria.DataSource = dt;
                cmbCategoria.DisplayMember = "Nombre";
                cmbCategoria.ValueMember = "Id_Categoria";
                cmbCategoria.SelectedIndex = -1;
            }
        }
        private void FormIngresarLibro_Load(object sender, EventArgs e)
        {
            CargarAutores();
            CargarCategorias();
        }
        private void btnGuardarLibro_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    // Validación básica
                    if (txtTitulo.Text == "")
                    {
                        MessageBox.Show("Ingresa el título del libro");
                        return;
                    }

                    if (cmbAutor.SelectedIndex == -1)
                    {
                        MessageBox.Show("Selecciona un autor");
                        return;
                    }

                    if (cmbCategoria.SelectedIndex == -1)
                    {
                        MessageBox.Show("Selecciona una categoría");
                        return;
                    }

                    // Obtener valores
                    string titulo = txtTitulo.Text;
                    int idAutor = Convert.ToInt32(cmbAutor.SelectedValue);
                    int idCategoria = Convert.ToInt32(cmbCategoria.SelectedValue);
                    string editorial = txtEditorial.Text;
                    int paginas = 0;

                    if (txtPaginas.Text != "")
                    {
                        paginas = Convert.ToInt32(txtPaginas.Text);
                    }

                    bool disponible = chkDisponible.Checked;

                    // Query
                    string query = "INSERT INTO Libros (Titulo, Id_Autor, Id_Categoria, Editorial, Num_Paginas, Disponible) " +
                                   "VALUES (@titulo, @autor, @categoria, @editorial, @paginas, @disponible)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@titulo", titulo);
                    cmd.Parameters.AddWithValue("@autor", idAutor);
                    cmd.Parameters.AddWithValue("@categoria", idCategoria);
                    cmd.Parameters.AddWithValue("@editorial", editorial);
                    cmd.Parameters.AddWithValue("@paginas", paginas);
                    cmd.Parameters.AddWithValue("@disponible", disponible);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Libro guardado correctamente");

                    // limpiamos los campos
                    txtTitulo.Clear();
                    txtEditorial.Clear();
                    txtPaginas.Clear();
                    cmbAutor.SelectedIndex = -1;
                    cmbCategoria.SelectedIndex = -1;
                    chkDisponible.Checked = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
    }
