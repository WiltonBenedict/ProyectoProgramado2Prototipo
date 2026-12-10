using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProyectoProgramado2Grupo4.Class.Matricula
{
    public class MatriculaListCLS
    {
        public int IdMatricula { get; set; }
        public int IdGrupo { get; set; }
        public int IdEstudiante { get; set; }

        [Display(Name = "Fecha de matrícula")]
        public DateTime FechaMatricula { get; set; } = DateTime.UtcNow;
        public short Estado { get; set; }

        [Display(Name = "Nota")]
        [Range(0, 100, ErrorMessage = "El campo {0} debe estar entre {1} y {2}.")]
        public decimal? Nota { get; set; }

        /*
         Estado

        Activa = 1,
        Retirada = 2,
        Anulada = 3,
        Aprobada = 4,
        Reprobada = 5
         
         */
    }
}
