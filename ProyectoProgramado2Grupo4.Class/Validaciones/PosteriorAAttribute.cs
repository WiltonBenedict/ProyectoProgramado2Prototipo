using System.ComponentModel.DataAnnotations;

namespace ProyectoProgramado2Grupo4.Class.Validaciones
{
    /// <summary>Valida que el valor sea mayor que el de otra propiedad del mismo modelo (fechas u horas).</summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class PosteriorAAttribute : ValidationAttribute
    {
        private readonly string _otraPropiedad;

        public PosteriorAAttribute(string otraPropiedad)
        {
            _otraPropiedad = otraPropiedad;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var otra = validationContext.ObjectType.GetProperty(_otraPropiedad)?.GetValue(validationContext.ObjectInstance);

            if (value is IComparable actual && otra is not null && actual.CompareTo(otra) <= 0)
            {
                return new ValidationResult(ErrorMessage, new[] { validationContext.MemberName! });
            }

            return ValidationResult.Success;
        }
    }
}
