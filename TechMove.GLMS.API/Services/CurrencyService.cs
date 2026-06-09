using System.Net.Http;
using System.Text.Json;
namespace TechMove.GLMS.API.Services
{
    public class CurrencyService
    {
        private readonly HttpClient _httpClient;
        public CurrencyService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<double> ConvertUsdToZar(double usdAmount)
        {
            var response = await _httpClient.GetAsync("https://api.exchangerate-api.com/v4/latest/USD");

            if (!response.IsSuccessStatusCode)
                throw new Exception("Failed to fetch exchange rates.");

            var jsonString = await response.Content.ReadAsStringAsync();
            var json = JsonDocument.Parse(jsonString);

            var rate = json.RootElement
                .GetProperty("rates")
                .GetProperty("ZAR")
                .GetDouble();

            return usdAmount * rate;
        }
        }
}
