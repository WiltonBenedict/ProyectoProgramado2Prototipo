using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using ProyectoProgramado2Grupo4.Class.Validaciones;

namespace ProyectoProgramado2Grupo4.Class.PeriodoAcademico
{
    public class PeriodoAcademicoListCLS
    {
        public int IdPeriodo { get; set; }

        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El campo {0} es obligatorio."), StringLength(30, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Fecha de inicio")]
        public DateOnly FechaInicio { get; set; }
        [Display(Name = "Fecha de fin")]
        [PosteriorA(nameof(FechaInicio), ErrorMessage = "La fecha de fin debe ser posterior a la fecha de inicio.")]
        public DateOnly FechaFin { get; set; }
        public bool Estado { get; set; } = true;
    }
}
