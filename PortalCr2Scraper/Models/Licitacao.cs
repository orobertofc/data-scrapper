using System.Text.Json.Serialization;

namespace PortalCr2Scraper.Models;

public sealed class Licitacao
{
    [JsonPropertyName("ordem_sequencial")]
    public string OrdemSequencial { get; set; } = string.Empty;

    [JsonPropertyName("modalidade")]
    public string Modalidade { get; set; } = string.Empty;

    [JsonPropertyName("numero")]
    public string Numero { get; set; } = string.Empty;

    [JsonPropertyName("objeto")]
    public string Objeto { get; set; } = string.Empty;

    [JsonPropertyName("data_publicacao")]
    public string DataPublicacao { get; set; } = string.Empty;

    [JsonPropertyName("valor_estimado")]
    public string ValorEstimado { get; set; } = string.Empty;

    [JsonPropertyName("valor_homologado")]
    public string ValorHomologado { get; set; } = string.Empty;

    [JsonPropertyName("situacao")]
    public string Situacao { get; set; } = string.Empty;

    [JsonPropertyName("ano")]
    public string Ano { get; set; } = string.Empty;

    [JsonPropertyName("data_abertura")]
    public string DataAbertura { get; set; } = string.Empty;

    [JsonPropertyName("hora_certame")]
    public string HoraCertame { get; set; } = string.Empty;

    [JsonPropertyName("detalhes_url")]
    public string DetalhesUrl { get; set; } = string.Empty;

    [JsonPropertyName("documentos")]
    public List<Documento> Documentos { get; set; } = [];
}
