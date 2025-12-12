using Newtonsoft.Json;

namespace WebAppEmpMVC.HttpClients
{
    public class GenericHttpClient : IGenericHttpClient
    {
        public readonly HttpClient _client;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _contextAccessor;

        public GenericHttpClient(HttpClient client, IConfiguration configuration, IHttpContextAccessor contextAccessor)
        {
            _client = client;
            _configuration = configuration;
            _contextAccessor = contextAccessor;

            _client.Timeout = TimeSpan.FromMinutes(5); 
        }

        private void SetBaseUrl(bool isAddressApi)
        {
            if (isAddressApi)
                _client.BaseAddress = new Uri(_configuration["ApiClientConfiguration:AddressApiUrl"]);
            else
                _client.BaseAddress = new Uri(_configuration["ApiClientConfiguration:EmployeeApiUrl"]);
        }


        public async Task<TResponse> GetAsAsync<TResponse>(string address,bool isAddressApi=false)
        {
            SetBaseUrl(isAddressApi);
            AddToken();
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, address);
            HttpResponseMessage response = await _client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                TResponse userResponse = JsonConvert.DeserializeObject<TResponse>(result);
                return userResponse;
            }
            var errorResult = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<TResponse>(errorResult);
        }

        public async Task<TResponse> PostAsAsync<TResponse>(string Address, dynamic dynamicRequest, bool isAddressApi = false)
        {
            SetBaseUrl(isAddressApi);
            AddToken();
            var request = new HttpRequestMessage(HttpMethod.Post, Address);
            request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            request.Headers.AcceptEncoding.Add(new System.Net.Http.Headers.StringWithQualityHeaderValue("gzip"));
            request.Content = new StringContent(JsonConvert.SerializeObject(dynamicRequest));
            request.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            var response = await _client.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                TResponse userResponse = JsonConvert.DeserializeObject<TResponse>(result);
                return userResponse;
            }
            string errorResult = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<TResponse>(errorResult);
        }

        public async Task<bool> PutAsAsync<TResponse>(string Address, dynamic dynamicRequest, TResponse isUpdated, bool isAddressApi = false)
        {
            SetBaseUrl(isAddressApi);
            AddToken();
            var request = new HttpRequestMessage(HttpMethod.Put, Address);
            request.Headers.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            request.Headers.AcceptEncoding.Add(new System.Net.Http.Headers.StringWithQualityHeaderValue("gzip"));
            request.Content = new StringContent(JsonConvert.SerializeObject(dynamicRequest));
            request.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
            
            var response = await _client.SendAsync(request);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsAsync(string address, bool isAddressApi = false)
        {
            SetBaseUrl(isAddressApi);
            AddToken();

            var response = await _client.DeleteAsync(address);

            return response.IsSuccessStatusCode;
        }

        private void AddToken()
        {
            var token = _contextAccessor.HttpContext?.Session.GetString("token"); 

            if (!string.IsNullOrEmpty(token))
            {
                _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
            else
                _client.DefaultRequestHeaders.Authorization = null;
        }
    }
}
