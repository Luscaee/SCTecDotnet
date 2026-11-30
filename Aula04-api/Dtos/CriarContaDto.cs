using System.ComponentModel.DataAnnotations;

public record CriarContaDto(
    [property: Range(1, int.MaxValue)] int ClienteId,
    [property: Range(1000, 9999999)] int Numero,
    [property: Required] string Tipo,
    [property: Range(0.01, double.MaxValue)] decimal SaldoInicial
);