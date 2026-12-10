using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProyectoProgramado2Grupo4.Class.Curso
{
    public class CursoListCLS
    {
        public int IdCurso { get; set; }

        [Display(Name = "Código")]
        [Required(ErrorMessage = "El campo {0} es obligatorio."), StringLength(100, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
        public string Codigo { get; set; } = string.Empty;

        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El campo {0} es obligatorio."), StringLength(100, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Créditos")]
        [Range(1, 12, ErrorMessage = "El campo {0} debe estar entre {1} y {2}.")]
        public int Creditos { get; set; }

        public bool Estado { get; set; } = true;
    }
}
