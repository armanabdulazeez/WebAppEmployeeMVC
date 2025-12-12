namespace WebAppEmpMVC.HttpClients
{
    public interface IGenericHttpClient
    {
        Task<TResponse> GetAsAsync<TResponse>(string address, bool isAddressApi=false);
        Task<TResponse> PostAsAsync<TResponse>(string address, dynamic request, bool isAddressApi=false);
        Task<bool> PutAsAsync<TResponse>(string address, dynamic request, TResponse defaultResponse, bool isAddressApi = false);
        Task<bool> DeleteAsAsync(string address, bool isAddressApi = false);
    }
}
