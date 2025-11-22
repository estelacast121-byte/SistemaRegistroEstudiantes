using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class Estudiante
    {
        public string Carnet { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Edad { get; set; }
        public string Carrera { get; set; }
    }

    public class EstudianteDAL
    {
        // Leer la cadena de conexión desde App.config
        private static string cadenaConexion =
            ConfigurationManager.ConnectionStrings["ConexionBD"].ConnectionString;

        public static List<Estudiante> ObtenerTodos()
        {
            var lista = new List<Estudiante>();

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                con.Open();
                string query = "SELECT Carnet, Nombre, Apellido, Edad, Carrera FROM Estudiantes";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Estudiante
                        {
                            Carnet = dr["Carnet"].ToString(),
                            Nombre = dr["Nombre"].ToString(),
                            Apellido = dr["Apellido"].ToString(),
                            Edad = (int)dr["Edad"],
                            Carrera = dr["Carrera"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        public static Estudiante BuscarPorCarnet(string carnet)
        {
            Estudiante est = null;

            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                con.Open();
                string query = "SELECT Carnet, Nombre, Apellido, Edad, Carrera " +
                               "FROM Estudiantes WHERE Carnet = @Carnet";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Carnet", carnet);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            est = new Estudiante
                            {
                                Carnet = dr["Carnet"].ToString(),
                                Nombre = dr["Nombre"].ToString(),
                                Apellido = dr["Apellido"].ToString(),
                                Edad = (int)dr["Edad"],
                                Carrera = dr["Carrera"].ToString()
                            };
                        }
                    }
                }
            }

            return est;
        }

        public static void Agregar(Estudiante estudiante)
        {
            using (SqlConnection con = new SqlConnection(cadenaConexion))
            {
                con.Open();
                string query = "INSERT INTO Estudiantes (Carnet, Nombre, Apellido, Edad, Carrera) " +
                               "VALUES (@Carnet, @Nombre, @Apellido, @Edad, @Carrera)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Carnet", estudiante.Carnet);
                    cmd.Parameters.AddWithValue("@Nombre", estudiante.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", estudiante.Apellido);
                    cmd.Parameters.AddWithValue("@Edad", estudiante.Edad);
                    cmd.Parameters.AddWithValue("@Carrera", estudiante.Carrera);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
