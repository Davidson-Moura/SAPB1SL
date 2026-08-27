using System.Text.Json.Serialization;

namespace Api.Domain.SLs.Connections
{
    internal class SLConnectionInfos
    {
        [JsonIgnore]
        internal string? UserName { get; set; }
        [JsonIgnore]
        internal string? CompanyDB { get; set; }
        [JsonIgnore]
        internal string? SessionId { get; set; }
        [JsonIgnore]
        internal string? SAPVersion { get; set; }
        [JsonIgnore]
        internal DateTime ExpireDate { get; set; }
        [JsonIgnore]
        internal bool IsExpired => DateTime.Now.AddMinutes(10) >= ExpireDate;
    }
}
