using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProyectoProgramado2Grupo4.Class.Carrera
{
    public class CarreraListCLS
    {
        public int IdCarrera { get; set; }

        [Required, StringLength(20)]
        public string Codigo { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Range(1, 20)]
        public short DuracionSemestres { get; set; }

        public bool Estado { get; set; } = true;
    }
}
