using Microsoft.Data.SqlClient;
namespace BOOKSTAR
{
    public partial class FormularioLogin : Form
    {
        public FormularioLogin()
        {
            InitializeComponent();
        }
        private void FormularioLogin_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }
        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            string contra = txtContrasena.Text;

            try
            {
                SqlConnection con = Conexion.ObtenerConexion();
                string query = "SELECT Rol FROM Usuarios WHERE Nombre = @nombre AND Contra = @contra";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@contra", contra);

                object resultado = cmd.ExecuteScalar(); //utilizamos object para obtener
                //cualquier resultado

                if (resultado != null)
                {
                    string rol = resultado.ToString();

                    MessageBox.Show("Conexión Establecida, Bienvenido " + rol);

                    if (rol == "ADMIN")
                    {
                        FormAdmin admin = new FormAdmin();
                        admin.Show();
                        this.Hide();
                    }
                    else
                    {
                        FormUsuario usuario = new FormUsuario();
                        usuario.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormRegistro registro = new FormRegistro(); //creamos el form y le damos un nombre para llamarlo
            this.Hide(); //escondemos la ventana del Login
            registro.Show(); //mostramos la ventana para el Registro
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
