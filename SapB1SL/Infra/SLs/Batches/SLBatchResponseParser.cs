using System.Net.Http.Headers;
using SapB1SL.Domain.SLs.Batches;
using System.Text.Json;
using SapB1SL.Domain.Exceptions;
using SapB1SL.Domain.SLs.Errors;

namespace SapB1SL.Infra.SLs.Batches
{
    /// <summary>
    /// Interpreta a resposta multipart/mixed de um batch da Service Layer: separa o boundary
    /// externo (por operação avulsa ou por changeset, com seu próprio boundary aninhado) e, dentro
    /// de cada parte, o Content-ID (cabeçalho MIME da parte) e a sub-resposta HTTP em si (status,
    /// cabeçalhos e corpo). Tolerante a variação na quantidade de linhas em branco ao redor dos
    /// boundaries — só a presença dos marcadores "--boundary" importa.
    /// </summary>
    public class SLBatchResponseParser : ISLBatchResponseParser
    {
        public async Task<SLBatchResponse> ParseAsync(HttpResponseMessage response)
        {
            if (response == null) throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.SLError, nameof(response));

            var boundary = ExtractBoundary(response.Content.Headers.ContentType)
                ?? throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.TheBatchResponseDidNotSpecifyTheMultipartBoundaryInTheContentType);

            var body = await response.Content.ReadAsStringAsync();
            return Parse(boundary, body);
        }

        public SLBatchResponse Parse(string boundary, string body)
        {
            var parts = new List<ISLBatchResponsePart>();

            foreach (var rawPart in SplitMultipart(body, boundary))
            {
                var (headers, content) = SplitMimeHeaders(rawPart);
                var contentType = headers.GetValueOrDefault("Content-Type", string.Empty);

                if (contentType.Contains("multipart/mixed", StringComparison.OrdinalIgnoreCase))
                {
                    var nestedBoundary = ExtractBoundaryFromHeaderValue(contentType)
                        ?? throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.ABatchResponseChangesetDidNotSpecifyTheBoundary);

                    var operations = new List<SLBatchOperationResponse>();
                    foreach (var nestedRawPart in SplitMultipart(content, nestedBoundary))
                        operations.Add(ParseOperation(nestedRawPart));

                    parts.Add(new SLBatchChangesetResponse(operations));
                }
                else
                {
                    parts.Add(ParseOperation(rawPart));
                }
            }

            return new SLBatchResponse(parts);
        }

        private static SLBatchOperationResponse ParseOperation(string rawPart)
        {
            var (mimeHeaders, httpRaw) = SplitMimeHeaders(rawPart);
            var operation = new SLBatchOperationResponse();

            if (mimeHeaders.TryGetValue("Content-ID", out var contentIdValue) && int.TryParse(contentIdValue.Trim(), out var contentId))
                operation.ContentId = contentId;

            var (statusCode, reasonPhrase, httpHeaders, httpBody) = ParseHttpResponse(httpRaw);
            operation.StatusCode = statusCode;
            operation.ReasonPhrase = reasonPhrase;
            foreach (var header in httpHeaders) operation.Headers[header.Key] = header.Value;
            operation.RawBody = httpBody;

            if (!string.IsNullOrWhiteSpace(httpBody))
            {
                try
                {
                    using var document = JsonDocument.Parse(httpBody);
                    operation.Json = document.RootElement.Clone();
                }
                catch (JsonException)
                {
                    // Corpo não é um JSON válido — mantém RawBody para o chamador inspecionar.
                }
            }

            if (!operation.IsSuccess && operation.Json is not null)
            {
                try
                {
                    var error = operation.GetValue<SLErroMessage>();
                    operation.ErrorCode = error?.error?.code.ToString();
                    operation.ErrorMessage = error?.error?.message?.value;
                }
                catch (JsonException)
                {
                    // Corpo de erro não seguiu o envelope padrão da Service Layer.
                }
            }

            return operation;
        }

        /// <summary>Separa os cabeçalhos MIME de uma parte (antes da primeira linha em branco) do restante do conteúdo.</summary>
        private static (Dictionary<string, string> Headers, string Content) SplitMimeHeaders(string raw)
        {
            var normalized = raw.Replace("\r\n", "\n").TrimStart('\n');
            var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            var blankLineIndex = normalized.IndexOf("\n\n", StringComparison.Ordinal);
            if (blankLineIndex < 0) return (headers, normalized);

            var headerBlock = normalized[..blankLineIndex];
            var rest = normalized[(blankLineIndex + 2)..];

            foreach (var line in headerBlock.Split('\n'))
            {
                var colon = line.IndexOf(':');
                if (colon <= 0) continue;
                headers[line[..colon].Trim()] = line[(colon + 1)..].Trim();
            }

            return (headers, rest);
        }

        /// <summary>Interpreta a sub-resposta HTTP bruta (status line + cabeçalhos + corpo) de uma parte "application/http".</summary>
        private static (int StatusCode, string ReasonPhrase, Dictionary<string, string> Headers, string Body) ParseHttpResponse(string raw)
        {
            var lines = raw.Replace("\r\n", "\n").Split('\n');

            var i = 0;
            while (i < lines.Length && !lines[i].StartsWith("HTTP/", StringComparison.OrdinalIgnoreCase)) i++;
            if (i >= lines.Length) throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.BatchResponseInUnexpectedFormatHTTPStatusNotFound);

            var statusLineParts = lines[i].Split(' ', 3);
            var statusCode = statusLineParts.Length > 1 && int.TryParse(statusLineParts[1], out var code) ? code : 0;
            var reasonPhrase = statusLineParts.Length > 2 ? statusLineParts[2].Trim() : string.Empty;
            i++;

            var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) { i++; break; }
                var colon = lines[i].IndexOf(':');
                if (colon <= 0) continue;
                headers[lines[i][..colon].Trim()] = lines[i][(colon + 1)..].Trim();
            }

            var body = string.Join("\n", lines.Skip(i)).Trim();
            return (statusCode, reasonPhrase, headers, body);
        }

        /// <summary>Divide o corpo multipart pelo boundary informado, descartando o preâmbulo e o marcador de fechamento ("--boundary--").</summary>
        private static List<string> SplitMultipart(string body, string boundary)
        {
            var delimiter = "--" + boundary;
            var normalized = body.Replace("\r\n", "\n");
            var segments = normalized.Split(new[] { delimiter }, StringSplitOptions.None);

            var parts = new List<string>();
            for (var i = 1; i < segments.Length; i++)
            {
                var segment = segments[i];
                if (segment.TrimStart('\n', '\r').StartsWith("--", StringComparison.Ordinal)) continue;
                parts.Add(segment.Trim('\n', '\r'));
            }

            return parts;
        }

        private static string? ExtractBoundary(MediaTypeHeaderValue? contentType)
        {
            if (contentType is null) return null;
            var boundaryParam = contentType.Parameters.FirstOrDefault(p => string.Equals(p.Name, "boundary", StringComparison.OrdinalIgnoreCase));
            return boundaryParam?.Value?.Trim('"');
        }

        private static string? ExtractBoundaryFromHeaderValue(string contentTypeValue)
        {
            const string marker = "boundary=";
            var idx = contentTypeValue.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return null;

            var value = contentTypeValue[(idx + marker.Length)..].Trim();
            var semicolon = value.IndexOf(';');
            if (semicolon >= 0) value = value[..semicolon];
            return value.Trim('"', ' ');
        }
    }
}
