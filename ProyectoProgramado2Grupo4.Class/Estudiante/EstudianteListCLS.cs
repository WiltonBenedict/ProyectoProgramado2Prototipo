using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProyectoProgramado2Grupo4.Class.Estudiante
{
    public class EstudianteListCLS
    {
        public int IdEstudiante { get; set; }
        public int IdCarrera { get; set; }

        [Required, StringLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Apellido1 { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Apellido2 { get; set; }

        [Required, EmailAddress, StringLength(100)]
        public string Correo { get; set; } = string.Empty;
        public DateOnly FechaNacimiento { get; set; }
        public DateOnly FechaIngreso { get; set; }
        public short Estado { get; set; }


        /*
         Estado
        Activo = 1,
        Inactivo = 2,
        Graduado = 3,
        Suspendido = 4,
        Retirado = 5
         */
    }
}
