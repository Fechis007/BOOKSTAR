using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace BOOKSTAR
{
    public partial class FormRegistro : Form
    {
        public FormRegistro()
        {
            InitializeComponent();
        }

        private void btnRegistrate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Conexion.ObtenerConexion())
            {
                // validamos los campos 
                if (txtNombre.Text == "" || txtContrasena.Text == "" || txtConfirmaContra.Text == "")
                {
                    MessageBox.Show("Completa todos los campos");
                    return;
                }

                // validamos que coincidan la contraseña
                if (txtContrasena.Text != txtConfirmaContra.Text)
                {
                    MessageBox.Show("Las contraseñas no coinciden");
                    return;
                }

                // verificar si existe el usuario
                string consulta = "SELECT COUNT(*) FROM Usuarios WHERE Nombre = @Nombre";
                SqlCommand cmdCheck = new SqlCommand(consulta, con);
                cmdCheck.Parameters.AddWithValue("@Nombre", txtNombre.Text);

                int existe = Convert.ToInt32(cmdCheck.ExecuteScalar());

                if (existe > 0)
                {
                    MessageBox.Show("Ese usuario ya está registrado");
                    return;
                }

                //se ingresa el usuario
                string insert = "INSERT INTO Usuarios (Nombre, Contra, Rol) VALUES (@Nombre, @Contra, 'USUARIO')";
                SqlCommand cmdInsert = new SqlCommand(insert, con);

                cmdInsert.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                cmdInsert.Parameters.AddWithValue("@Contra", txtContrasena.Text);

                cmdInsert.ExecuteNonQuery();

                MessageBox.Show("Usuario Registrado");
                txtNombre.Clear();
                txtContrasena.Clear();
                txtConfirmaContra.Clear();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            FormularioLogin login = new FormularioLogin();
            login.Show();
            this.Close();
        }
        private void FormRegistro_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }
    }
}
