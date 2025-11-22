using System;
using System.Collections.Generic;
using CapaDatos;

namespace CapaNegocio
{
    public class EstudianteBLL
    {
        // Obtener la lista completa de estudiantes
        public List<Estudiante> ObtenerEstudiantes()
        {
            return EstudianteDAL.ObtenerTodos();
        }

        // Agregar un estudiante nuevo y devolver "OK" o un mensaje de error
        public string AgregarEstudiante(Estudiante estudiante)
        {
            try
            {
                // Validaciones básicas de negocio
                if (string.IsNullOrWhiteSpace(estudiante.Carnet))
                    return "El carnet es obligatorio.";

                if (string.IsNullOrWhiteSpace(estudiante.Nombre))
                    return "El nombre es obligatorio.";

                if (estudiante.Edad <= 0)
                    return "La edad debe ser mayor que cero.";

                // Validar que no exista ya un estudiante con ese carnet
                var existente = EstudianteDAL.BuscarPorCarnet(estudiante.Carnet);
                if (existente != null)
                    return "Ya existe un estudiante con ese carnet.";

                // Si todo está bien, lo agregamos en la BD
                EstudianteDAL.Agregar(estudiante);

                return "OK";
            }
            catch (Exception ex)
            {
                // Devolver el mensaje de error para mostrarlo en el formulario
                return "Error al agregar el estudiante: " + ex.Message;
            }
        }

        // Buscar un estudiante por carnet
        public Estudiante BuscarEstudiante(string carnet)
        {
            if (string.IsNullOrWhiteSpace(carnet))
                return null;

            return EstudianteDAL.BuscarPorCarnet(carnet);
        }
    }
}
