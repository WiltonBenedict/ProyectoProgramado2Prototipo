using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using ProyectoProgramado2Grupo4.Class.Validaciones;

namespace ProyectoProgramado2Grupo4.Class.Estudiante
{
    public class EstudianteListCLS
    {
        public int IdEstudiante { get; set; }
        [Display(Name = "Carrera")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una carrera.")]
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
        [FechaNoFutura(ErrorMessage = "La fecha de nacimiento no puede ser futura.")]
        public DateOnly FechaNacimiento { get; set; }
        [Display(Name = "Fecha de ingreso")]
        [PosteriorA(nameof(FechaNacimiento), ErrorMessage = "La fecha de ingreso debe ser posterior a la fecha de nacimiento.")]
        public DateOnly FechaIngreso { get; set; }
        [Display(Name = "Estado")]
        [Range(1, 5, ErrorMessage = "Debe seleccionar un estado válido.")]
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
