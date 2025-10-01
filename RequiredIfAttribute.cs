using System.ComponentModel.DataAnnotations;

public class RequiredIfAttribute : ValidationAttribute
{
    private string _propertyName;
    private object _desiredValue;

    public RequiredIfAttribute(string propertyName, object desiredValue)
    {
        _propertyName = propertyName;
        _desiredValue = desiredValue;
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var instance = validationContext.ObjectInstance;
        var type = instance.GetType();
        
        var propertyValue = type.GetProperty(_propertyName)?.GetValue(instance, null);
        
        // Comparação: se a propriedade é maior que 2010 (ano modelo) então required
        if (propertyValue is int anoModelo && anoModelo > 2010)
        {
            if (value == null || (value is decimal? && ((decimal?)value).HasValue == false))
            {
                return new ValidationResult(ErrorMessage ?? $"O campo {validationContext.DisplayName} é obrigatório para veículos com ano modelo maior que 2010.");
            }
        }

        return ValidationResult.Success;
    }
}