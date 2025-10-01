using System.ComponentModel.DataAnnotations;
using System.Linq;

public class RenavamValidoAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            return ValidationResult.Success;

        string renavam = value.ToString().Trim();

        // Remove caracteres não numéricos
        renavam = new string(renavam.Where(char.IsDigit).ToArray());

        if (renavam.Length != 11)
            return new ValidationResult("Renavam deve conter 11 dígitos.");

        if (!ValidarDigitoRenavam(renavam))
            return new ValidationResult("Renavam inválido.");

        return ValidationResult.Success;
    }

    private bool ValidarDigitoRenavam(string renavam)
    {
        if (renavam.Length != 11) return false;

        // Cálculo do dígito verificador do Renavam
        int[] pesos = { 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        int soma = 0;

        for (int i = 0; i < 10; i++)
        {
            soma += int.Parse(renavam[i].ToString()) * pesos[i];
        }

        int resto = soma % 11;
        int digitoVerificador = 11 - resto;

        if (digitoVerificador >= 10)
            digitoVerificador = 0;

        return digitoVerificador == int.Parse(renavam[10].ToString());
    }
}