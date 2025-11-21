using System.Collections.Generic;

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
        private static List<Estudiante> estudiantes = new List<Estudiante>()
        {
            new Estudiante { Carnet = "E001", Nombre = "Ana",   Apellido = "Martínez", Edad = 20, Carrera = "Ingeniería en Software" },
            new Estudiante { Carnet = "E002", Nombre = "Luis",  Apellido = "Gómez",    Edad = 22, Carrera = "Diseño Gráfico" },
            new Estudiante { Carnet = "E003", Nombre = "Karla", Apellido = "López",    Edad = 21, Carrera = "Sistemas Computacionales" }
        };

        public static List<Estudiante> ObtenerTodos()
        {
            // Retornamos una nueva lista para evitar manipular directamente la lista interna desde UI
            return new List<Estudiante>(estudiantes);
        }

        public static Estudiante BuscarPorCarnet(string carnet)
        {
            return estudiantes.Find(e => e.Carnet == carnet);
        }

        public static void Agregar(Estudiante estudiante)
        {
            estudiantes.Add(estudiante);
        }
    }
}
