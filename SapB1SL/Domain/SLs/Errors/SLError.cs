using System.Text.Json;

namespace SapB1SL.Domain.SLs.Errors
{
    public class SLErroMessage
    {
        public SLError error { get; set; }
    }
    public class SLError
    {
        public int code { get; set; }
        public SLMessage message { get; set; }
    }
    public class SLMessage
    {
        public string lang { get; set; }
        public string value { get; set; }
    }
    public class SapErrorExtractor
    {
        public static (string Code, string Message) ExtractError(string jsonResponse)
        {
            using var doc = JsonDocument.Parse(jsonResponse);
            var root = doc.RootElement;

            if (!root.TryGetProperty("error", out var errorEl))
                return ("Unknown", "Erro não identificado.");

            string code = "Unknown";
            if (errorEl.TryGetProperty("code", out var codeEl))
            {
                code = codeEl.ValueKind == JsonValueKind.Number
                    ? codeEl.GetInt32().ToString()
                    : codeEl.GetString() ?? "Unknown";
            }

            string message = "Sem mensagem de erro.";
            if (errorEl.TryGetProperty("message", out var messageEl))
            {
                if (messageEl.ValueKind == JsonValueKind.String)
                {
                    message = messageEl.GetString() ?? "";
                }
                else if (messageEl.ValueKind == JsonValueKind.Object && messageEl.TryGetProperty("value", out var valueEl))
                {
                    message = valueEl.GetString() ?? "";
                }
            }

            return (code, message);
        }
    }
}
