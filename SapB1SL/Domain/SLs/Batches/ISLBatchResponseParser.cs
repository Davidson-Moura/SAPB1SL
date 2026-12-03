using System.Net.Http;

namespace SapB1SL.Domain.SLs.Batches
{
    /// <summary>
    /// Interpreta a resposta multipart/mixed de um POST para "$batch" da Service Layer, devolvendo
    /// status, cabeçalhos, Content-ID, agrupamento por changeset e o corpo (bruto e como JSON) de
    /// cada operação.
    /// </summary>
    public interface ISLBatchResponseParser
    {
        /// <summary>Lê o Content-Type (para o boundary externo) e o corpo da resposta HTTP e interpreta o batch inteiro.</summary>
        Task<SLBatchResponse> ParseAsync(HttpResponseMessage response);

        /// <summary>Interpreta o batch a partir do boundary externo e do corpo já em mãos (útil para testes/reprocessamento).</summary>
        SLBatchResponse Parse(string boundary, string body);
    }
}
