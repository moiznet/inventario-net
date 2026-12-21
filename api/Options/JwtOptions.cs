using System.ComponentModel.DataAnnotations;
namespace Inventario.Api.Options;

public class JwtOptions
{
    [Required] public string Issuer { get; init; } = "";
    [Required] public string Audience { get; init; } = "";
    [Required, MinLength(32)] public string Key { get; init; } = "";
    [Range(1, 1440)] public int ExpiraMinutos { get; init; } = 30;
}