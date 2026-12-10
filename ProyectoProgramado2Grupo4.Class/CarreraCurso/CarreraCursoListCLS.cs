using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProyectoProgramado2Grupo4.Class.CarreraCurso
{
    public class CarreraCursoListCLS
    {
        public int IdCarreraCurso { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una carrera")]
        public int IdCarrera { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un curso")]
        public int IdCurso { get; set; }

        [Display(Name = "Cuatrimestre")]
        [Range(1, 20, ErrorMessage = "El campo {0} debe estar entre {1} y {2}.")]
        public short Cuatrimestre { get; set; }
        public bool Estado { get; set; }
    }
}
