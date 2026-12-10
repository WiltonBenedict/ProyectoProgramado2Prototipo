using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProyectoProgramado2Grupo4.Class.Carrera
{
    public class CarreraListCLS
    {
        public int IdCarrera { get; set; }

        [Display(Name = "Código")]
        [Required(ErrorMessage = "El campo {0} es obligatorio."), StringLength(20, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
        public string Codigo { get; set; } = string.Empty;

        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El campo {0} es obligatorio."), StringLength(100, ErrorMessage = "El campo {0} no puede superar los {1} caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Duración (semestres)")]
        [Range(1, 20, ErrorMessage = "El campo {0} debe estar entre {1} y {2}.")]
        public short DuracionSemestres { get; set; }

        public bool Estado { get; set; } = true;
    }
}
