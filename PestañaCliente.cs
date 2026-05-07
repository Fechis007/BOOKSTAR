using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
namespace BOOKSTAR.Clases
    {
        internal class PestañaClientes
        {
            public async Task<DataTable> ObtenerClientes(string filtro = "")
            {
                DataTable dt = new DataTable();

                await Task.Run(async () =>
                {
                    await Task.Delay(1500);
                    using (SqlConnection con = Conexion.ObtenerConexion())
                    {
                        string query = @"SELECT Id_Usuario AS ID, 
                                            Nombre, 
                                            Rol 
                                     FROM Usuarios
                                     WHERE Nombre LIKE @filtro";

                        SqlDataAdapter da = new SqlDataAdapter(query, con);
                        da.SelectCommand.Parameters.AddWithValue("@filtro", $"%{filtro}%");
                        da.Fill(dt);
                    }
                });
                return dt;
            }
        }
    }
