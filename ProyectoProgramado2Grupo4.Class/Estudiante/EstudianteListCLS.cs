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

        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El campo {0} es obligatorio."), StringLength(50, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Primer apellido")]
        [Required(ErrorMessage = "El campo {0} es obligatorio."), StringLength(50, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
        public string Apellido1 { get; set; } = string.Empty;

        [Display(Name = "Segundo apellido")]
        [StringLength(50, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
        public string? Apellido2 { get; set; }

        [Display(Name = "Correo electrónico")]
        [Required(ErrorMessage = "El campo {0} es obligatorio."), EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido."), StringLength(100, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
        public string Correo { get; set; } = string.Empty;
        [Display(Name = "Fecha de nacimiento")]
        public DateOnly FechaNacimiento { get; set; }
        [Display(Name = "Fecha de ingreso")]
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
