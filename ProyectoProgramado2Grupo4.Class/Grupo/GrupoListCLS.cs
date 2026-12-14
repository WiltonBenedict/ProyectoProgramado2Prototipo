using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using ProyectoProgramado2Grupo4.Class.Validaciones;

namespace ProyectoProgramado2Grupo4.Class.Grupo
{
    public class GrupoListCLS
    {
        public int IdGrupo { get; set; }
        [Display(Name = "Curso")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un curso.")]
        public int IdCurso { get; set; }
        [Display(Name = "Periodo")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un periodo.")]
        public int IdPeriodo { get; set; }

        [Display(Name = "Día")]
        [Range(1, 7, ErrorMessage = "Debe seleccionar un día de la semana.")]
        public short Dia { get; set; }
        [Display(Name = "Hora de inicio")]
        public TimeOnly HoraInicio { get; set; }
        [Display(Name = "Hora de fin")]
        [PosteriorA(nameof(HoraInicio), ErrorMessage = "La hora de fin debe ser posterior a la hora de inicio.")]
        public TimeOnly HoraFin { get; set; }

        [Display(Name = "Capacidad")]
        [Range(1, 200, ErrorMessage = "El campo {0} debe estar entre {1} y {2}.")]
        public int Capacidad { get; set; }

        public bool Estado { get; set; } = true;
    }
}
