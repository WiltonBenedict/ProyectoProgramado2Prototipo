using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProyectoProgramado2Grupo4.Class.PeriodoAcademico
{
    public class PeriodoAcademicoListCLS
    {
        public int IdPeriodo { get; set; }

        [Required, StringLength(30)]
        public string Nombre { get; set; } = string.Empty;

        public DateOnly FechaInicio { get; set; }
        public DateOnly FechaFin { get; set; }
        public bool Estado { get; set; } = true;
    }
}
