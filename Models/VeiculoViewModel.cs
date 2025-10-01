using System.ComponentModel.DataAnnotations;

public class VeiculoViewModel
{
    [Required(ErrorMessage = "A placa é obrigatória")]
    [RegularExpression(@"^[A-Z]{3}[0-9][A-Z][0-9]{2}$", 
        ErrorMessage = "Placa deve estar no padrão Mercosul (ex: ABC1D23)")]
    [PlacaUnica(ErrorMessage = "Placa já cadastrada no sistema")]
    public string Placa { get; set; }

    [Required(ErrorMessage = "O Renavam é obrigatório")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "Renavam deve conter 11 dígitos")]
    [RenavamValido(ErrorMessage = "Renavam inválido")]
    public string Renavam { get; set; }

    [Required(ErrorMessage = "O chassi é obrigatório")]
    [RegularExpression(@"^[A-HJ-NPR-Z0-9]{17}$", 
        ErrorMessage = "Chassi deve conter 17 caracteres alfanuméricos sem as letras I, O, Q")]
    public string Chassi { get; set; }

    [Required(ErrorMessage = "O ano de fabricação é obrigatório")]
    [Range(1980, 2024, ErrorMessage = "Ano de fabricação deve estar entre 1980 e 2024")]
    public int AnoFabricacao { get; set; }

    [Required(ErrorMessage = "O ano do modelo é obrigatório")]
    [Range(1980, 2025, ErrorMessage = "Ano do modelo deve estar entre 1980 e 2025")]
    public int AnoModelo { get; set; }

    [Required(ErrorMessage = "O tipo de combustível é obrigatório")]
    public TipoCombustivel TipoCombustivel { get; set; }

    [RequiredIf("AnoModelo", 2011, ErrorMessage = "Valor do seguro é obrigatório para veículos com ano modelo maior que 2010")]
    [Range(500, double.MaxValue, ErrorMessage = "Valor do seguro deve ser no mínimo R$ 500,00")]
    public decimal? ValorSeguro { get; set; }

    [Required(ErrorMessage = "O nome do proprietário é obrigatório")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Nome deve ter entre 6 e 100 caracteres")]
    [RegularExpression(@"^[a-zA-ZÀÚÛÙÃÕÂÊÔÍÁÉÓÚÇÑãõâêôíáéóúçñ ]+$", 
        ErrorMessage = "Nome deve conter apenas letras e espaços")]
    public string NomeProprietario { get; set; }
}

public enum TipoCombustivel
{
    Gasolina,
    Diesel,
    Etanol,
    Flex,
    Elétrico,
    GNV
}