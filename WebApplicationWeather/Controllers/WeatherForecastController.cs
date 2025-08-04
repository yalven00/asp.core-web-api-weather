using Microsoft.AspNetCore.Mvc;

namespace WebApplicationWeather.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherForecastWithOpenWeatherController : ControllerBase
    {
        private readonly ILogger<WeatherForecastWithOpenWeatherController> _logger;        
        private string API_KEY = "api_key"; 
        private string BASE_URL = "https://api.openweathermap.org/data/2.5/weather"; 
        public WeatherForecastWithOpenWeatherController(ILogger<WeatherForecastWithOpenWeatherController> logger)
        {
            _logger = logger;
        }        // Get weather by city name
        [HttpGet("city/{cityName}", Name = "GetWeatherByCity")]
        public async Task<IActionResult> GetWeatherByCity(string cityName)
        {
            using var httpClient = new HttpClient();
            var url = $"{BASE_URL}?q={cityName}&appid={API_KEY}&units=metric";
            var response = await httpClient.GetAsync(url); if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return Ok(content);
            }
            return StatusCode((int)response.StatusCode, "Error fetching weather data");
        }
    }
}
