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
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }

        [Range(1, 200)]
        public int Capacidad { get; set; }

        public bool Estado { get; set; } = true;
    }
}
