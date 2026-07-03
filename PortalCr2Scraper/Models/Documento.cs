using System.Text.Json.Serialization;

namespace PortalCr2Scraper.Models;

public sealed class Documento
{
    [JsonPropertyName("data_publicacao")]
    public string DataPublicacao { get; set; } = string.Empty;

    [JsonPropertyName("descricao")]
    public string Descricao { get; set; } = string.Empty;

    [JsonPropertyName("nome_arquivo")]
    public string NomeArquivo { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("arquivos_extraidos")]
    public List<string> ArquivosExtraidos { get; set; } = [];
}
