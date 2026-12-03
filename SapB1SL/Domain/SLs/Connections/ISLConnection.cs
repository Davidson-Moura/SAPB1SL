using SapB1SL.Domain.SLs.Batches;
using SapB1SL.Domain.SLs.Queries;
using SapB1SL.Domain.SLs.Models.Connections;
using System.Text.Json;

namespace SapB1SL.Domain.SLs.Connections
{
    public interface ISLConnection
    {
        public static readonly JsonSerializerOptions JsonOptions;
        Task<bool> LoginAsync();
        Task LogoutAsync();
        Task<T?> GetAsync<T>(SLODataQuery query);
        Task<T?> PostAsync<T>(SLODataQuery query, object body);
        Task<bool> PatchAsync(SLODataQuery query, object body);
        Task<bool> DeleteAsync(SLODataQuery query);
        Task<SLBatchResponse> BatchAsync<T>(SLBatchRequest request);
        Task Test(SLLoginParameters parameters);
    }
}
