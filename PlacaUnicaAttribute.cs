using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class PlacaUnicaAttribute : ValidationAttribute
{
    private static readonly List<string> _placasCadastradas = new List<string>();

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is string placa && !string.IsNullOrEmpty(placa))
        {
            if (_placasCadastradas.Contains(placa.ToUpper()))
            {
                return new ValidationResult("Placa já cadastrada no sistema.");
            }
        }
        return ValidationResult.Success;
    }

    public static void AdicionarPlaca(string placa)
    {
        _placasCadastradas.Add(placa.ToUpper());
    }
}