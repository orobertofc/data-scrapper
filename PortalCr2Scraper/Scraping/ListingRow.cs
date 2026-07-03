using System.Text.Json.Serialization;
using PortalCr2Scraper.Models;

namespace PortalCr2Scraper.Scraping;

internal sealed class ListingRow
{
    [JsonPropertyName("groupItemIndex")]
    public int GroupItemIndex { get; set; }

    [JsonPropertyName("ordem")]
    public string Ordem { get; set; } = string.Empty;

    [JsonPropertyName("modalidade")]
    public string Modalidade { get; set; } = string.Empty;

    [JsonPropertyName("numero")]
    public string Numero { get; set; } = string.Empty;

    [JsonPropertyName("objeto")]
    public string Objeto { get; set; } = string.Empty;

    [JsonPropertyName("data_pub")]
    public string DataPublicacao { get; set; } = string.Empty;

    [JsonPropertyName("valor_est")]
    public string ValorEstimado { get; set; } = string.Empty;

    [JsonPropertyName("valor_hom")]
    public string ValorHomologado { get; set; } = string.Empty;

    [JsonPropertyName("situacao")]
    public string Situacao { get; set; } = string.Empty;

    [JsonIgnore]
    public string DetailsUrl { get; set; } = string.Empty;

    public Licitacao ToLicitacao() => new()
    {
        OrdemSequencial = Ordem,
        Modalidade = Modalidade,
        Numero = Numero,
        Objeto = Objeto,
        DataPublicacao = DataPublicacao,
        ValorEstimado = ValorEstimado,
        ValorHomologado = ValorHomologado,
        Situacao = Situacao,
        DetalhesUrl = DetailsUrl
    };
}
