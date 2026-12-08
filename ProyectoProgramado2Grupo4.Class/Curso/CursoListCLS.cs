using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProyectoProgramado2Grupo4.Class.Curso
{
    public class CursoListCLS
    {
        public int IdCurso { get; set; }

        [Required, StringLength(100)]
        public string Codigo { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Range(1, 12)]
        public int Creditos { get; set; }

        public bool Estado { get; set; } = true;
    }
}
