using System.Globalization;

namespace SapB1SL.Domain.SLs.Queries
{
    /// <summary>
    /// Formata valores .NET como literais OData para uso em $filter/$apply — strings entre aspas
    /// simples (com escape de aspas embutidas), datas como string ISO entre aspas (formato aceito
    /// pela Service Layer, não o literal datetime'...' do OData v2 clássico), booleanos/ números sem
    /// aspas. Use SLODataValue.Property(...)/Raw(...) para inserir um token sem formatação (nome de
    /// propriedade, outra expressão já pronta, etc.) em vez de um valor literal.
    /// </summary>
    public static class SLODataValue
    {
        public static SLODataRawValue Property(string name) => new(name);
        public static SLODataRawValue Raw(string token) => new(token);

        public static string Format(object? value)
        {
            switch (value)
            {
                case null:
                    return "null";
                case SLODataRawValue raw:
                    return raw.Value;
                case bool b:
                    return b ? "true" : "false";
                case string s:
                    return Quote(s);
                case Guid g:
                    return Quote(g.ToString());
                case DateTime dt:
                    return Quote(dt.TimeOfDay == TimeSpan.Zero ? dt.ToString("yyyy-MM-dd") : dt.ToString("yyyy-MM-ddTHH:mm:ss"));
                case DateTimeOffset dto:
                    return Quote(dto.ToString("yyyy-MM-ddTHH:mm:ss"));
                case sbyte or byte or short or ushort or int or uint or long or ulong or float or double or decimal:
                    return Convert.ToString(value, CultureInfo.InvariantCulture) ?? "0";
                case Enum e:
                    return Quote(e.ToString());
                default:
                    return Quote(value.ToString() ?? string.Empty);
            }
        }

        private static string Quote(string value) => "'" + value.Replace("'", "''") + "'";
    }

    /// <summary>Um token que deve ser inserido literalmente (sem aspas/escape) — ver SLODataValue.Property/Raw.</summary>
    public class SLODataRawValue
    {
        public string Value { get; }
        public SLODataRawValue(string value)
        {
            Value = value;
        }
    }
}
