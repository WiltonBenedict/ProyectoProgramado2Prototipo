using System.ComponentModel.DataAnnotations;

namespace ProyectoProgramado2Grupo4.Class.Validaciones
{
    /// <summary>Valida que una fecha (DateOnly) no sea posterior al día de hoy.</summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class FechaNoFuturaAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value) =>
            value is not DateOnly fecha || fecha <= DateOnly.FromDateTime(DateTime.Today);
    }
}
