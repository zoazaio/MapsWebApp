using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using GoogleMapsApi.Entities.Common;
using Microsoft.Extensions.Configuration;

namespace MapsWebApp.Services
{
    public class GoogleMapsService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public GoogleMapsService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["GoogleMaps:ApiKey"];

        }

        public async Task <(double lat, double lng)?> GeocodeAsync(string address)
        {
            if (string.IsNullOrEmpty(_apiKey))
                throw new SystemException("Google Maps API Key is missing.");

            var url = $"https://maps.googleapis.com/maps/api/geocode/json?address={Uri.EscapeDataString(address)}&key={_apiKey}";

            try
            {
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return null;

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                var results = doc.RootElement.GetProperty("results");
                if (results.GetArrayLength() == 0)
                    return null;

                var location = results[0].GetProperty("geometry").GetProperty("location");
                double lat = location.GetProperty("lat").GetDouble();
                double lng = location.GetProperty("lng").GetDouble();

                return (lat, lng);
            }
            catch (HttpRequestException)
            { return null; }
        }
    }
}
