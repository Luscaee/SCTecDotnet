using System.ComponentModel.DataAnnotations;

public record ValorDto (
    [property: Range(0.01 ,double.MaxValue)] decimal Valor
);