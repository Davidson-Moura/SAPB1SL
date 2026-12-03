using System.Text.Json;
using System.Text.Json.Serialization;

namespace SapB1SL.Domain.SLs.Batches
{
    /// <summary>
    /// Resposta de uma única operação de um batch da Service Layer: status HTTP, todos os
    /// cabeçalhos da sub-resposta, o Content-ID que a correlaciona com a requisição original, o
    /// corpo bruto e — quando o corpo é JSON — o objeto já interpretado (Json) e, sob demanda, um
    /// tipo .NET forte (GetValue&lt;T&gt;).
    /// </summary>
    public class SLBatchOperationResponse : ISLBatchResponsePart
    {
        internal static readonly JsonSerializerOptions DefaultJsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        /// <summary>Content-ID declarado na sub-resposta — só presente quando a operação fazia parte de um changeset.</summary>
        public int? ContentId { get; set; }

        public int StatusCode { get; set; }
        public string ReasonPhrase { get; set; } = string.Empty;
        public bool IsSuccess => StatusCode is >= 200 and < 300;

        /// <summary>Todos os cabeçalhos HTTP da sub-resposta (Content-Type, ETag, Location, OData-Version, Preference-Applied, etc.).</summary>
        public Dictionary<string, string> Headers { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Atalho para Headers["Location"] — URI do recurso criado/afetado (ex.: ".../JournalEntries(907)"), quando presente.</summary>
        public string? Location => Headers.GetValueOrDefault("Location");

        /// <summary>Atalho para Headers["ETag"], quando presente.</summary>
        public string? ETag => Headers.GetValueOrDefault("ETag");

        /// <summary>Corpo bruto da sub-resposta (vazio para respostas sem conteúdo, ex.: 204 No Content).</summary>
        public string RawBody { get; set; } = string.Empty;

        /// <summary>Corpo interpretado como JSON, quando RawBody for um JSON válido; null caso contrário (corpo vazio ou não-JSON).</summary>
        [JsonIgnore]
        public JsonElement? Json { get; set; }

        /// <summary>Código do erro da Service Layer (error.code), preenchido só quando IsSuccess é false e o corpo segue o envelope padrão de erro.</summary>
        public string? ErrorCode { get; set; }

        /// <summary>Mensagem do erro da Service Layer (error.message.value), preenchida só quando IsSuccess é false e o corpo segue o envelope padrão de erro.</summary>
        public string? ErrorMessage { get; set; }

        /// <summary>Desserializa RawBody no tipo informado; null se não houver corpo.</summary>
        public T? GetValue<T>(JsonSerializerOptions? options = null)
        {
            if (string.IsNullOrWhiteSpace(RawBody)) return default;
            return JsonSerializer.Deserialize<T>(RawBody, options ?? DefaultJsonOptions);
        }
    }
}
