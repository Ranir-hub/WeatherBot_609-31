using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
using System.Net.Http.Metrics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Telegram.Bot.Types;


namespace WeatherBot
{
    public class Weather
    {
        private string apiKey = "zpka_757026bcfea04c36aaca4008badf75b1_c6550a22";
        public async Task<string?> GetLocationKey(string location)
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage {
                Method = HttpMethod.Get,
                RequestUri = new Uri($"https://dataservice.accuweather.com/locations/v1/cities/search?apikey={apiKey}&q={location}"),
            };

            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                var locations = JsonSerializer.Deserialize<List<JsonStructure.Location>>(body);
                if (locations.Count > 0)
                {
                    return locations[0].Key;
                }
            }
            return null;
        }

        public async Task <JsonStructure.WeatherNow> GetWeatherNow(string location)
        {
            var client = new HttpClient();
            string locationKey = await GetLocationKey(location);
            if (locationKey == null)
            {
                return null;
            }

            var request = new HttpRequestMessage { 
                Method = HttpMethod.Get,
                RequestUri = new Uri($"https://dataservice.accuweather.com/currentconditions/v1/{locationKey}?apikey={apiKey}&language=ru"),
            };

            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                var weather = JsonSerializer.Deserialize<List<JsonStructure.WeatherNow>>(body);
                if (weather != null)
                {
                    return weather[0];
                }
            }
            return null;
        }
        public async Task<List<JsonStructure.Weather12H>?> GetWeather12H(string location)
        {
            var client = new HttpClient();
            string locationKey = await GetLocationKey(location);
            if (locationKey == null)
            {
                return null;
            }

            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri($"https://dataservice.accuweather.com/forecasts/v1/hourly/12hour/{locationKey}?apikey={apiKey}&language=ru"),
            };

            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                var weather = JsonSerializer.Deserialize<List<JsonStructure.Weather12H>>(body);
                if (weather != null)
                {
                    return weather;
                }
            }
            return null;
        }
    }
}
