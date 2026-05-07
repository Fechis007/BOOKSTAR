using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace BOOKSTAR
{
    internal class Conexion
    {
        private static string cadena = "Server=localhost\\SQLEXPRESS;Database=LIBRERIA;Integrated Security=True;TrustServerCertificate=True;";
        public static SqlConnection ObtenerConexion()
        {
            SqlConnection con = new SqlConnection(cadena);
            con.Open();
            return con;
        }
    }
}
