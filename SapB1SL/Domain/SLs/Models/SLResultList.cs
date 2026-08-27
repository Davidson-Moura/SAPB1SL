using System.Text.Json.Serialization;

namespace Api.Domain.SLs.Models
{
    public class SLResultList<T>
    {
        [JsonPropertyName("@odata.count")]
        public long Count { get; set; }
        [JsonPropertyName("@odata.context")]
        public string Context { get; set; }
        [JsonPropertyName("value")]
        public List<T> Value { get; set; }
    }
}