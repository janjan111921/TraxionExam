using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.IO;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Exam1
{
    public class WeatherApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly ILogger<WeatherApiClient> _logger;
        public WeatherApiClient(string apiKey, ILogger<WeatherApiClient> logger)
        {
            _apiKey = apiKey ?? throw new ArgumentNullException(nameof(apiKey));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://api.openweathermap.org/data/2.5/");
        }

        public async Task<WeatherResponseJson> GetWeatherJsonAsync(string city)
        {
            HttpStatusCode? statusCode = null; 
            try
            {
                _logger.LogInformation($"Fetching JSON weather data for {city}...");
                string url = $"weather?q={city}&appid={_apiKey}";
                HttpResponseMessage response = await _httpClient.GetAsync(url);

                statusCode = response.StatusCode; 

                response.EnsureSuccessStatusCode(); 

                string jsonResponse = await response.Content.ReadAsStringAsync();
                _logger.LogDebug($"JSON Response: {jsonResponse}");
                return JsonConvert.DeserializeObject<WeatherResponseJson>(jsonResponse);
            }
            catch (HttpRequestException httpEx)
            {
                string statusMessage = statusCode.HasValue ? $"Status code: {(int)statusCode.Value} ({statusCode.Value})" : "Status code not available (pre-request error or unhandled)";
                _logger.LogError(httpEx, $"HTTP request failed for JSON weather data for {city}. {statusMessage}");
                throw;
            }
            catch (JsonException jsonEx)
            {
                _logger.LogError(jsonEx, $"JSON deserialization failed for weather data for {city}.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An unexpected error occurred while fetching JSON weather data for {city}.");
                throw;
            }
        }

        public async Task<WeatherResponseJson> GetWeatherJsonAsync(double lat, double lon)
        {
            HttpStatusCode? statusCode = null;
            try
            {
                _logger.LogInformation($"Fetching JSON weather data for coordinates Lat: {lat}, Lon: {lon}...");
                string url = $"weather?lat={lat}&lon={lon}&appid={_apiKey}";
                HttpResponseMessage response = await _httpClient.GetAsync(url);

                statusCode = response.StatusCode;

                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();
                _logger.LogDebug($"JSON Response for Lat: {lat}, Lon: {lon}: {jsonResponse}");
                return JsonConvert.DeserializeObject<WeatherResponseJson>(jsonResponse);
            }
            catch (HttpRequestException httpEx)
            {
                string statusMessage = statusCode.HasValue ? $"Status code: {(int)statusCode.Value} ({statusCode.Value})" : "Status code not available (pre-request error or unhandled)";
                _logger.LogError(httpEx, $"HTTP request failed for JSON weather data for coordinates Lat: {lat}, Lon: {lon}. {statusMessage}");
                throw;
            }
            catch (JsonException jsonEx)
            {
                _logger.LogError(jsonEx, $"JSON deserialization failed for weather data for coordinates Lat: {lat}, Lon: {lon}.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An unexpected error occurred while fetching JSON weather data for coordinates Lat: {lat}, Lon: {lon}.");
                throw;
            }
        }

        public async Task<WeatherResponseXml> GetWeatherXmlAsync(string city)
        {
            HttpStatusCode? statusCode = null; 
            try
            {
                _logger.LogInformation($"Fetching XML weather data for {city}...");
                string url = $"weather?q={city}&mode=xml&appid={_apiKey}";
                HttpResponseMessage response = await _httpClient.GetAsync(url);

                statusCode = response.StatusCode; 

                response.EnsureSuccessStatusCode(); 

                string xmlResponse = await response.Content.ReadAsStringAsync();
                _logger.LogDebug($"XML Response: {xmlResponse}");

                XmlSerializer serializer = new XmlSerializer(typeof(WeatherResponseXml));
                using (StringReader reader = new StringReader(xmlResponse))
                {
                    return (WeatherResponseXml)serializer.Deserialize(reader);
                }
            }
            catch (HttpRequestException httpEx)
            {
                string statusMessage = statusCode.HasValue ? $"Status code: {(int)statusCode.Value} ({statusCode.Value})" : "Status code not available (pre-request error or unhandled)";
                _logger.LogError(httpEx, $"HTTP request failed for XML weather data for {city}. {statusMessage}");
                throw;
            }
            catch (InvalidOperationException xmlEx) 
            {
                _logger.LogError(xmlEx, $"XML deserialization failed for weather data for {city}.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An unexpected error occurred while fetching XML weather data for {city}.");
                throw;
            }
        }

        public async Task<WeatherResponseXml> GetWeatherXmlAsync(double lat, double lon)
        {
            HttpStatusCode? statusCode = null;
            try
            {
                _logger.LogInformation($"Fetching XML weather data for coordinates Lat: {lat}, Lon: {lon}...");
                string url = $"weather?lat={lat}&lon={lon}&mode=xml&appid={_apiKey}";
                HttpResponseMessage response = await _httpClient.GetAsync(url);

                statusCode = response.StatusCode;

                response.EnsureSuccessStatusCode();

                string xmlResponse = await response.Content.ReadAsStringAsync();
                _logger.LogDebug($"XML Response for Lat: {lat}, Lon: {lon}: {xmlResponse}");

                XmlSerializer serializer = new XmlSerializer(typeof(WeatherResponseXml));
                using (StringReader reader = new StringReader(xmlResponse))
                {
                    return (WeatherResponseXml)serializer.Deserialize(reader);
                }
            }
            catch (HttpRequestException httpEx)
            {
                string statusMessage = statusCode.HasValue ? $"Status code: {(int)statusCode.Value} ({statusCode.Value})" : "Status code not available (pre-request error or unhandled)";
                _logger.LogError(httpEx, $"HTTP request failed for XML weather data for coordinates Lat: {lat}, Lon: {lon}. {statusMessage}");
                throw;
            }
            catch (InvalidOperationException xmlEx)
            {
                _logger.LogError(xmlEx, $"XML deserialization failed for weather data for coordinates Lat: {lat}, Lon: {lon}.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An unexpected error occurred while fetching XML weather data for coordinates Lat: {lat}, Lon: {lon}.");
                throw;
            }
        }
    }
}
