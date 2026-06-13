using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;

namespace WeatherAgent.Plugins
{
    public class WeatherPlugin
    {
        private readonly HttpClient _httpClient;
        private readonly string? _apiKey;

        public WeatherPlugin()
        {
            _httpClient = new HttpClient();
            _apiKey = Environment.GetEnvironmentVariable("WEATHER_API_KEY");
        }

        [KernelFunction, Description("获取指定城市的当前天气信息")]
        public async Task<string> GetCurrentWeatherAsync(
            [Description("城市名称，例如：北京、上海、London")] string city,
            [Description("可选：国家代码，例如：CN、US")] string? country = null)
        {
            try
            {
                if (string.IsNullOrEmpty(_apiKey))
                {
                    return $"⚠️  未配置天气 API Key。当前使用模拟数据：{city} 的天气是晴朗，温度 25°C";
                }

                var cityQuery = string.IsNullOrEmpty(country) ? city : $"{city},{country}";
                var url = $"https://api.openweathermap.org/data/2.5/weather?q={cityQuery}&appid={_apiKey}&units=metric&lang=zh_cn";

                var response = await _httpClient.GetFromJsonAsync<OpenWeatherResponse>(url);

                if (response == null)
                    return $"❌ 无法获取 {city} 的天气信息";

                var weatherDesc = response.Weather?.FirstOrDefault()?.Description ?? "未知";
                var temp = response.Main?.Temp ?? 0;
                var humidity = response.Main?.Humidity ?? 0;
                var windSpeed = response.Wind?.Speed ?? 0;

                return $"🌤️ {city} 当前天气：{weatherDesc}\n" +
                       $"🌡️ 温度：{temp}°C\n" +
                       $"💧 湿度：{humidity}%\n" +
                       $"🌬️ 风速：{windSpeed} m/s";
            }
            catch (Exception ex)
            {
                return $"❌ 获取天气失败: {ex.Message}";
            }
        }

        [KernelFunction, Description("获取指定城市的未来几天天气预报")]
        public async Task<string> GetWeatherForecastAsync(
            [Description("城市名称，例如：北京、上海、London")] string city,
            [Description("预报天数，最多5天")] int days = 3,
            [Description("可选：国家代码，例如：CN、US")] string? country = null)
        {
            try
            {
                if (string.IsNullOrEmpty(_apiKey))
                {
                    var forecast = new List<string>();
                    for (int i = 0; i < days; i++)
                    {
                        var date = DateTime.Now.AddDays(i).ToString("MM月dd日");
                        forecast.Add($"{date}: 晴朗，温度 {23 + i}°C");
                    }
                    return $"⚠️  未配置天气 API Key。{city} 的模拟预报：\n" + string.Join("\n", forecast);
                }

                var cityQuery = string.IsNullOrEmpty(country) ? city : $"{city},{country}";
                var url = $"https://api.openweathermap.org/data/2.5/forecast?q={cityQuery}&appid={_apiKey}&units=metric&lang=zh_cn";

                var response = await _httpClient.GetFromJsonAsync<OpenWeatherForecastResponse>(url);

                if (response == null)
                    return $"❌ 无法获取 {city} 的天气预报";

                var forecasts = response.List
                    .Where((_, i) => i % 8 == 0)
                    .Take(days)
                    .Select((item, index) =>
                    {
                        var date = DateTime.Now.AddDays(index).ToString("MM月dd日");
                        var weatherDesc = item.Weather?.FirstOrDefault()?.Description ?? "未知";
                        var temp = item.Main?.Temp ?? 0;
                        return $"{date}: {weatherDesc}，温度 {temp:F1}°C";
                    });

                return $"📅 {city} 未来{days}天天气预报：\n" + string.Join("\n", forecasts);
            }
            catch (Exception ex)
            {
                return $"❌ 获取天气预报失败: {ex.Message}";
            }
        }
    }

    public class OpenWeatherResponse
    {
        [JsonPropertyName("weather")]
        public List<WeatherInfo>? Weather { get; set; }

        [JsonPropertyName("main")]
        public MainInfo? Main { get; set; }

        [JsonPropertyName("wind")]
        public WindInfo? Wind { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }

    public class OpenWeatherForecastResponse
    {
        [JsonPropertyName("list")]
        public List<ForecastItem>? List { get; set; }
    }

    public class ForecastItem
    {
        [JsonPropertyName("dt_txt")]
        public string? DateTimeText { get; set; }

        [JsonPropertyName("main")]
        public MainInfo? Main { get; set; }

        [JsonPropertyName("weather")]
        public List<WeatherInfo>? Weather { get; set; }
    }

    public class WeatherInfo
    {
        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }

    public class MainInfo
    {
        [JsonPropertyName("temp")]
        public double Temp { get; set; }

        [JsonPropertyName("humidity")]
        public int Humidity { get; set; }
    }

    public class WindInfo
    {
        [JsonPropertyName("speed")]
        public double Speed { get; set; }
    }
}
