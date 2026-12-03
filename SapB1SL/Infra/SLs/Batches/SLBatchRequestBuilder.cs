using SapB1SL.Domain.SLs.Batches;
using SapB1SL.Domain.Exceptions;
using SapB1SL.Domain.SLs.Errors;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SapB1SL.Infra.SLs.Batches
{
    /// <summary>
    /// Gera o texto multipart/mixed de um batch request da Service Layer, reproduzindo o formato
    /// validado contra a SL: boundary externo "batch_{guid}", um boundary "changeset_{guid}" por
    /// changeset, e — dentro de um changeset — uma quebra de linha extra entre os cabeçalhos MIME da
    /// parte ("Content-Type: application/http" / "Content-Transfer-Encoding: binary") e o
    /// "Content-ID", antes da linha de requisição HTTP em si.
    /// </summary>
    public class SLBatchRequestBuilder : ISLBatchRequestBuilder
    {
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public SLBatchRequestContent Build(SLBatchRequest request)
        {
            if (request == null) throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.SLError, nameof(request));
            if (request.Parts.Count == 0) throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.TheBatchMustHaveAtLeastOneOperation);

            var batchBoundary = "batch_" + Guid.NewGuid();
            var sb = new StringBuilder();

            foreach (var part in request.Parts)
            {
                sb.Append("--").Append(batchBoundary).Append("\r\n");

                if (part is SLBatchChangeset changeset)
                {
                    if (changeset.Operations.Count == 0)
                        throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.ABatchChangesetWasAddedWithoutAnyOperations);

                    var changesetBoundary = "changeset_" + Guid.NewGuid();
                    sb.Append("Content-Type: multipart/mixed;boundary=").Append(changesetBoundary).Append("\r\n");
                    sb.Append("\r\n");

                    AssignContentIds(changeset.Operations);

                    foreach (var operation in changeset.Operations)
                    {
                        sb.Append("--").Append(changesetBoundary).Append("\r\n");
                        AppendOperation(sb, operation, includeContentId: true);
                    }

                    sb.Append("--").Append(changesetBoundary).Append("--\r\n");
                    sb.Append("\r\n");
                }
                else if (part is SLBatchOperation standalone)
                {
                    AppendOperation(sb, standalone, includeContentId: standalone.ContentId.HasValue);
                }
                else
                {
                    throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.UnsupportedBatchPartType, part.GetType().Name);
                }
            }

            sb.Append("--").Append(batchBoundary).Append("--\r\n");

            return new SLBatchRequestContent(batchBoundary, sb.ToString(), request);
        }

        private static void AssignContentIds(List<SLBatchOperation> operations)
        {
            var nextId = 1;
            foreach (var operation in operations)
            {
                operation.ContentId ??= nextId;
                nextId = operation.ContentId.Value + 1;
            }
        }

        private static void AppendOperation(StringBuilder sb, SLBatchOperation operation, bool includeContentId)
        {
            if (string.IsNullOrWhiteSpace(operation.Path)) throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.ABatchOperationWasAddedWithoutAPath);

            sb.Append("Content-Type: application/http\r\n");
            sb.Append("Content-Transfer-Encoding: binary\r\n");
            sb.Append("\r\n");

            if (includeContentId)
            {
                // Segunda quebra de linha antes do Content-ID — reproduz o formato de um batch
                // request validado contra a Service Layer.
                sb.Append("\r\n");
                sb.Append("Content-ID:").Append(operation.ContentId).Append("\r\n");
                sb.Append("\r\n");
            }

            sb.Append(operation.Method.Method).Append(' ').Append(operation.Path).Append(" HTTP/1.1\r\n");

            var hasBody = operation.Body is not null;
            if (hasBody && !operation.Headers.ContainsKey("Content-Type"))
                sb.Append("Content-Type: application/json\r\n");

            foreach (var header in operation.Headers)
                sb.Append(header.Key).Append(": ").Append(header.Value).Append("\r\n");

            sb.Append("\r\n");

            if (hasBody)
            {
                sb.Append(JsonSerializer.Serialize(operation.Body, _jsonOptions));
                sb.Append("\r\n");
            }
        }
    }
}
