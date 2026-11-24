using System.Net.Http;
using System.Text.Json;
using WeatherApp.Models;
using System.Collections.Generic;

namespace WeatherApp.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient = new();

        public async Task<WeatherData> GetCurrentWeatherAsync()
        {
            string url =
    "https://api.open-meteo.com/v1/forecast" +
    "?latitude=35.6895" +
    "&longitude=139.6917" +
    "&current=temperature_2m,relative_humidity_2m,wind_speed_10m,weather_code" +
    "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max" +
    "&timezone=Asia/Tokyo";

            var response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            string json =
                await response.Content.ReadAsStringAsync();

            using JsonDocument doc =
                JsonDocument.Parse(json);

            double temperature =
                doc.RootElement
                   .GetProperty("current")
                   .GetProperty("temperature_2m")
                   .GetDouble();

            double humidity =
    doc.RootElement
       .GetProperty("current")
       .GetProperty("relative_humidity_2m")
       .GetDouble();

            double windSpeed =
                doc.RootElement
                   .GetProperty("current")
                   .GetProperty("wind_speed_10m")
                   .GetDouble();

            int weatherCode =
                doc.RootElement
                   .GetProperty("current")
                   .GetProperty("weather_code")
                   .GetInt32();

            var daily =
    doc.RootElement.GetProperty("daily");

            var dates =
                daily.GetProperty("time");

            var weatherCodes =
                daily.GetProperty("weather_code");

            var maxTemps =
                daily.GetProperty("temperature_2m_max");

            var minTemps =
                daily.GetProperty("temperature_2m_min");

            var rainProbabilities =
                daily.GetProperty("precipitation_probability_max");

            List<DailyForecast> forecasts = new();

            for (int i = 0; i < dates.GetArrayLength(); i++)
            {
                forecasts.Add(new DailyForecast
                {
                    Date = DateTime
                        .Parse(dates[i].GetString()!)
                        .ToString("MM/dd"),

                    WeatherDescription =
                        GetWeatherDescription(
                            weatherCodes[i].GetInt32()),

                    MaxTemperature =
                        maxTemps[i].GetDouble(),

                    MinTemperature =
                        minTemps[i].GetDouble(),

                    PrecipitationProbability =
                        rainProbabilities[i].GetInt32()
                });
            }


            return new WeatherData
            {
                Temperature = temperature,

                Humidity = humidity,

                WindSpeed = windSpeed,

                WeatherDescription =
        GetWeatherDescription(weatherCode),

                DailyForecasts = forecasts
            };
        }

        private string GetWeatherDescription(int weatherCode)
        {
            return weatherCode switch
            {
                0 => "快晴",
                1 => "晴れ",
                2 => "一部曇り",
                3 => "曇り",
                45 => "霧",
                48 => "着氷性霧",

                51 => "弱い霧雨",
                53 => "霧雨",
                55 => "強い霧雨",

                61 => "弱い雨",
                63 => "雨",
                65 => "強い雨",

                71 => "弱い雪",
                73 => "雪",
                75 => "大雪",

                80 => "にわか雨",
                81 => "強いにわか雨",
                82 => "激しいにわか雨",

                95 => "雷雨",

                _ => "不明"
            };
        }
    }
}