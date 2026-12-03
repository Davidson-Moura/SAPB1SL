using SapB1SL.Domain.SLs.Models.Connections;
using System.Text.Json.Serialization;
using SapB1SL.Domain.SLs.Connections;
using SapB1SL.Domain.SLs.Batches;
using SapB1SL.Domain.SLs.Queries;
using SapB1SL.Domain.Extensions;
using SapB1SL.Domain.SLs.Errors;
using SapB1SL.Domain.Exceptions;
using SapB1SL.Infra.SLs.Batches;
using SapB1SL.Domain.SLs;
using System.Text.Json;
using System.Text;
using System.Net;
using SapB1SL.Domain.SLs.Entities.Enums;

namespace SapB1SL.Infra.SLs
{
    public class SLConnection : ISLConnection, IDisposable
    {
        private readonly SLLoginParameters _parameters;
        private readonly ISLBatchRequestBuilder _sLBatchRequestBuilder;
        private readonly ISLBatchResponseParser _sLBatchResponseParser;

        public static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        private static readonly Dictionary<SLSessionKey, SLConnectionInfos> _connections = new ();
        private HttpClient _httpClient;

        public SLConnection(
            SLLoginParameters parameters,
            ISLBatchRequestBuilder? sLBatchRequestBuilder = null,
            ISLBatchResponseParser? sLBatchResponseParser = null
        )
        {
            _parameters = parameters;
            _sLBatchRequestBuilder = sLBatchRequestBuilder ?? new SLBatchRequestBuilder();
            _sLBatchResponseParser = sLBatchResponseParser ?? new SLBatchResponseParser();
        }
        private async Task<SLConnectionInfos> GetConnectionInfos()
        {
            if (!_connections.ContainsKey(_parameters.Key)) await LoginAsync();

            return _connections.TryGetValue(_parameters.Key, out SLConnectionInfos slConnectionInfos) ? slConnectionInfos
                : throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.InvalidSLParameters);
        }
        private async Task SetHttp()
        {
            var connection = await GetConnectionInfos();

            if (connection.IsExpired) await LoginAsync();
            else if (_httpClient is not null) return;

            var uri = SapB1SLURLExtension.NormalizeServiceLayerUri(_parameters.URL);

            var cookieContainer = new CookieContainer();
            var cookie = new Cookie("B1SESSION", connection.SessionId)
            {
                //HttpOnly = true,
                //Secure = true,
                //Path = "/"
            };

            cookieContainer.Add(uri, cookie);
            var handler = new HttpClientHandler { CookieContainer = cookieContainer };

            if (!_parameters.SLL_Only) handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            _httpClient = new HttpClient(handler) { BaseAddress = uri };
            _httpClient.DefaultRequestHeaders.Accept.ParseAdd("application/json");
        }
        public async Task<bool> LoginAsync()
        {
            try
            {
                var result = await InternalLoginAsync(_parameters);
                if (!_connections.ContainsKey(_parameters.Key)) _connections.Add(_parameters.Key, new SLConnectionInfos());
                var connection = await GetConnectionInfos();

                connection.UserName = _parameters.UserName;
                connection.CompanyDB = _parameters.CompanyDB;
                connection.SessionId = result.SessionId;
                connection.SAPVersion = result.Version;
                connection.Language = _parameters.Language;
                connection.ExpireDate = DateTime.Now.AddMinutes(result.SessionTimeout - 4);
                return true;
            }
            catch (SAP_B1_SLException exSL) { throw exSL; }
            catch (Exception ex)
            {
                throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.SLLoginError, ex.Message);
            }
        }
        private async Task<SLLoginResult> InternalLoginAsync(SLLoginParameters parameter)
        {
            string? language = parameter.Language == SLSuppLangEnum.ln_Null ? null : parameter.Language.ToString();

            var payload = new
            {
                CompanyDB = parameter.CompanyDB,
                UserName = parameter.UserName,
                Password = parameter.GetPassword(),
                Language = language
            };

            using var content = BuildJsonContent(payload);
            var uri = SapB1SLURLExtension.NormalizeServiceLayerUri(parameter.URL);

            var cookieContainer = new CookieContainer();
            var handler = new HttpClientHandler { CookieContainer = cookieContainer };
            if (!parameter.SLL_Only)
                handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            var httpClient = new HttpClient(handler) { BaseAddress = uri };
            httpClient.DefaultRequestHeaders.Accept.ParseAdd("application/json");

            using var response = await httpClient.PostAsync("Login", content);

            var result = await response.Content.ReadAsStringAsync();
            
            if (!response.IsSuccessStatusCode)
            {
                var error = SapErrorExtractor.ExtractError(result);
                string msg = error.Message ?? "";

                throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.SLLoginError, msg)
                {
                    SLCode = error.Code,
                    SLMessage = msg
                };
            }
            if (string.IsNullOrEmpty(result)) throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.InvalidSLLoginReponse);
            var rsultJson = JsonSerializer.Deserialize<SLLoginResult>(result);
            if (rsultJson is null) throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.InvalidSLLoginReponse);

            return rsultJson;
        }
        public async Task LogoutAsync()
        {
            try
            {
                await SetHttp();
                await _httpClient.PostAsync("Logout", null);
            }
            catch (Exception ex)
            {
                throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.SLLogoutError, ex.Message);
            }
        }
        public async Task<T?> GetAsync<T>(SLODataQuery query)
        {
            await SetHttp();

            using var response = await _httpClient.GetAsync(query.Build());
            await VerifyError(response);

            return await ReadJsonAsync<T>(response);
        }
        public async Task<T?> PostAsync<T>(SLODataQuery query, object body)
        {
            await SetHttp();

            using var content = BuildJsonContent(body);
            using var response = await _httpClient.PostAsync(query.Build(), content);
            await VerifyError(response);

            return await ReadJsonAsync<T>(response);
        }

        public async Task<bool> PatchAsync(SLODataQuery query, object body)
        {
            await SetHttp();

            using var content = BuildJsonContent(body);
            using var response = await _httpClient.PatchAsync(query.Build(), content);
            await VerifyError(response);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(SLODataQuery query)
        {
            await SetHttp();

            using var response = await _httpClient.DeleteAsync(query.Build());
            await VerifyError(response);
            return response.IsSuccessStatusCode;
        }
        public async Task<SLBatchResponse> BatchAsync<T>(SLBatchRequest request)
        {
            await SetHttp();

            var bachContent = _sLBatchRequestBuilder.Build(request);
            using var content = new StringContent(bachContent.Body, Encoding.UTF8, "application/json");
            using var response = await _httpClient.PostAsync(SLResource.Batch, content);
            await VerifyError(response);

            var result = await _sLBatchResponseParser.ParseAsync(response);

            return result;
        }

        public async Task Test(SLLoginParameters parameter)
        {
            try
            {
                if (parameter is null) throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.InvalidSLParameters);
                parameter.Validate();
                await InternalLoginAsync(parameter);
            }
            catch (SAP_B1_SLException exSL) { 
                throw exSL;
            }
            catch (Exception ex)
            {
                throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.SLLoginError, ex.Message);
            }
        }
        private static StringContent BuildJsonContent(object body) =>
            new(JsonSerializer.Serialize(body, JsonOptions), Encoding.UTF8, "application/json");
        private static async Task<T?> ReadJsonAsync<T>(HttpResponseMessage response)
        {
            var json = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(json)) return default;
            return JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        private async Task VerifyError(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var jsonStr = await response.Content.ReadAsStringAsync();
                var error = SapErrorExtractor.ExtractError(jsonStr);

                string msg = error.Message ?? "";

                throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.SLError, msg) {
                    SLCode = error.Code,
                    SLMessage = msg
                };
            }
        }
        public void Dispose()
        {
            _httpClient?.Dispose();
        }
        private class SLLoginResult
        {
            [JsonPropertyName("odata.metadata")]
            public string odatametadata { get; set; }
            public string SessionId { get; set; }
            public string Version { get; set; }
            /// <summary>
            /// Em minutos
            /// </summary>
            public int SessionTimeout { get; set; }
        }
    }   
}