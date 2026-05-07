using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BOOKSTAR
{
    internal class PestañaLibros
    {
        public async Task<DataTable> ObtenerLibros(string filtro = "")
        {
            DataTable dt = new DataTable();

            await Task.Run(async () =>
            {
                await Task.Delay(1500);
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    string query = @"SELECT L.Id_Libro AS ID,
                                            L.Titulo,
                                            A.Nombre AS Autor,
                                            C.Nombre AS Categoria,
                                            L.Editorial,
                                            L.Num_Paginas AS Paginas,
                                            CASE WHEN L.Disponible = 1 
                                                 THEN 'Disponible' 
                                                 ELSE 'Prestado' 
                                            END AS Estado
                                     FROM Libros L
                                     INNER JOIN Autores A ON L.Id_Autor = A.Id_Autor
                                     INNER JOIN Categorias C ON L.Id_Categoria = C.Id_Categoria
                                     WHERE L.Titulo LIKE @filtro";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@filtro", $"%{filtro}%");
                    da.Fill(dt);
                }
            });
            return dt;
        }
    }
}
