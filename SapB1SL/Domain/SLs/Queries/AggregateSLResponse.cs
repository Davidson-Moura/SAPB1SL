using System.Text.Json.Serialization;

namespace SapB1SL.Domain.SLs.Queries
{
    public class AggregateSLResponse<T> where T : class, new()
    {
        [JsonPropertyName("@odata.context")]
        public string ODataContext { get; set; }
        public List<T> value { get; set; }
    }
}
