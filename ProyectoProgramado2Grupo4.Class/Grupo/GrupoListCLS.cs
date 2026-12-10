using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProyectoProgramado2Grupo4.Class.Grupo
{
    public class GrupoListCLS
    {
        public int IdGrupo { get; set; }
        public int IdCurso { get; set; }
        public int IdPeriodo { get; set; }

        public short Dia { get; set; }
        [Display(Name = "Hora de inicio")]
        public TimeOnly HoraInicio { get; set; }
        [Display(Name = "Hora de fin")]
        public TimeOnly HoraFin { get; set; }

        [Display(Name = "Capacidad")]
        [Range(1, 200, ErrorMessage = "El campo {0} debe estar entre {1} y {2}.")]
        public int Capacidad { get; set; }

        public bool Estado { get; set; } = true;
    }
}
