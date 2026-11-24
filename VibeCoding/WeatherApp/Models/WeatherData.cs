using System.Collections.Generic;

namespace WeatherApp.Models
{
    public class WeatherData
    {
        public double Temperature { get; set; }

        public double Humidity { get; set; }

        public double WindSpeed { get; set; }

        public string WeatherDescription { get; set; } = "";

        public List<DailyForecast> DailyForecasts { get; set; }
            = new();
    }
}