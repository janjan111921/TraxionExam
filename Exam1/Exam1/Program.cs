using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Console;

namespace Exam1
{
    public class Program
    {
        private static ILoggerFactory _loggerFactory;
        private static ILogger<Program> _logger;
        static async Task Main(string[] args)
        {
            _loggerFactory = LoggerFactory.Create(builder =>
            {
                builder
                    .AddConsole() 
                    .SetMinimumLevel(LogLevel.Debug);
            });
            _logger = _loggerFactory.CreateLogger<Program>();

            _logger.LogInformation("Weather Application Started.");

            string apiKey = "99bf3ffbc523418be9648ab853348c42"; 
            if (string.IsNullOrEmpty(apiKey) || apiKey == "OPENWEATHERMAP_API_KEY")
            {
                _logger.LogError("Please replace 'OPENWEATHERMAP_API_KEY' with your actual API key from openweathermap.org.");
                Console.WriteLine("Please replace 'OPENWEATHERMAP_API_KEY' with your actual API key from openweathermap.org.");
                _logger.LogInformation("Weather Application Exited due to missing API key.");
                return;
            }

            string city = "London"; // Example city
            double latitude = 44.34; // Example latitude
            double longitude = 10.99; // Example longitude

            var weatherApiClient = new WeatherApiClient(apiKey, _loggerFactory.CreateLogger<WeatherApiClient>());

            
            Console.WriteLine($"\n--- Fetching Weather for {city} (JSON) ---");
            try
            {
                WeatherResponseJson jsonWeather = await weatherApiClient.GetWeatherJsonAsync(city);
                if (jsonWeather != null)
                {
                    Console.WriteLine($"City: {jsonWeather.Name}, Country: {jsonWeather.Sys.Country}");
                    Console.WriteLine($"Temperature: {jsonWeather.Main.Temp}°C"); 
                    Console.WriteLine($"Description: {jsonWeather.Weather[0].Description}");
                    _logger.LogInformation($"Successfully retrieved JSON weather for {city}. Temperature: {jsonWeather.Main.Temp}°C");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to get JSON weather for {city}.");
                Console.WriteLine($"Error getting JSON weather for city: {ex.Message}");
            }

            Console.WriteLine($"\n--- Fetching Weather for {city} (XML) ---");
            try
            {
                WeatherResponseXml xmlWeather = await weatherApiClient.GetWeatherXmlAsync(city);
                if (xmlWeather != null)
                {
                    Console.WriteLine($"City: {xmlWeather.City.Name}, Country: {xmlWeather.City.Country}");
                    Console.WriteLine($"Temperature: {xmlWeather.Temperature.Value}°C");
                    Console.WriteLine($"Description: {xmlWeather.Weather.Value}");
                    _logger.LogInformation($"Successfully retrieved XML weather for {city}. Temperature: {xmlWeather.Temperature.Value}°C");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to get XML weather for {city}.");
                Console.WriteLine($"Error getting XML weather for city: {ex.Message}");
            }


            Console.WriteLine($"\n--- Fetching Weather for Lat: {latitude}, Lon: {longitude} (JSON) ---");
            try
            {
                WeatherResponseJson jsonWeatherCoords = await weatherApiClient.GetWeatherJsonAsync(latitude, longitude);
                if (jsonWeatherCoords != null)
                {
                    Console.WriteLine($"City: {jsonWeatherCoords.Name}, Country: {jsonWeatherCoords.Sys.Country}");
                    Console.WriteLine($"Temperature: {jsonWeatherCoords.Main.Temp}°C");
                    Console.WriteLine($"Description: {jsonWeatherCoords.Weather[0].Description}");
                    _logger.LogInformation($"Successfully retrieved JSON weather for Lat: {latitude}, Lon: {longitude}. Temperature: {jsonWeatherCoords.Main.Temp}°C");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to get JSON weather for Lat: {latitude}, Lon: {longitude}.");
                Console.WriteLine($"Error getting JSON weather for coordinates: {ex.Message}");
            }

            Console.WriteLine($"\n--- Fetching Weather for Lat: {latitude}, Lon: {longitude} (XML) ---");
            try
            {
                WeatherResponseXml xmlWeatherCoords = await weatherApiClient.GetWeatherXmlAsync(latitude, longitude);
                if (xmlWeatherCoords != null)
                {
                    Console.WriteLine($"City: {xmlWeatherCoords.City.Name}, Country: {xmlWeatherCoords.City.Country}");
                    Console.WriteLine($"Temperature: {xmlWeatherCoords.Temperature.Value}°C");
                    Console.WriteLine($"Description: {xmlWeatherCoords.Weather.Value}");
                    _logger.LogInformation($"Successfully retrieved XML weather for Lat: {latitude}, Lon: {longitude}. Temperature: {xmlWeatherCoords.Temperature.Value}°C");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to get XML weather for Lat: {latitude}, Lon: {longitude}.");
                Console.WriteLine($"Error getting XML weather for coordinates: {ex.Message}");
            }

            _logger.LogInformation("Weather Application Finished.");
            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();

            _loggerFactory.Dispose();
        }
    }
}