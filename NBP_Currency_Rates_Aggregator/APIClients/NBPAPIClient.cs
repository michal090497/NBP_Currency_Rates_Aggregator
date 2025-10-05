using Newtonsoft.Json;

namespace NBP_Currency_Rates_Aggregator.APIClients
{
    public class NBPAPIClient
    {
        private readonly HttpClient httpClient;
        private readonly string tablesUri = "https://api.nbp.pl/api/exchangerates/tables/";

        public NBPAPIClient(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }
        public async Task<T> FetchTableBDataAsync<T>() => await FetchDataAsync<T>(tablesUri, "B");
        private async Task<T> FetchDataAsync<T>(string baseUri, string endpointUri)
        {
            try
            {
                HttpResponseMessage response = await httpClient.GetAsync(baseUri + endpointUri);
                response.EnsureSuccessStatusCode();
                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(responseContent) ?? throw new NullReferenceException();
            }
            catch (Exception ex)
            {
                return default;
            }
        }
    }
}
