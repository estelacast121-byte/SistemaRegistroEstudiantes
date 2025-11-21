using System.Collections.Generic;
using CapaDatos;

namespace CapaNegocio
{
    public class EstudianteBLL
    {
        public List<Estudiante> ObtenerEstudiantes()
        {
            return EstudianteDAL.ObtenerTodos();
        }

        public Estudiante BuscarEstudiante(string carnet)
        {
            return EstudianteDAL.BuscarPorCarnet(carnet);
        }

        public string AgregarEstudiante(Estudiante e)
        {
            // pequeña validación: carnet no puede estar vacío ni duplicado
            if (string.IsNullOrWhiteSpace(e.Carnet))
                return "El carnet es obligatorio.";

            var existente = EstudianteDAL.BuscarPorCarnet(e.Carnet);
            if (existente != null)
                return $"Ya existe un estudiante con carnet {e.Carnet}.";

            EstudianteDAL.Agregar(e);
            return "OK";
        }
    }
}
