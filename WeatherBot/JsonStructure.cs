using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WeatherBot
{
    public class JsonStructure
    {
        public class Location
        {
            [JsonPropertyName("Key")]
            public string? Key { get; set; }
        }

        //Для текущей
        public class WeatherNow
        {
            [JsonPropertyName("LocalObservationDateTime")]
            public string? LocalObservationDateTime { get; set; }

            [JsonPropertyName("Temperature")]
            public Temperature Temperature { get; set; } = new Temperature();

            [JsonPropertyName("WeatherText")]
            public string? WeatherText { get; set; }
        }
        public class Temperature
        {
            [JsonPropertyName("Metric")]
            public Metric Metric { get; set; } = new Metric();
        }
        public class Metric
        {
            [JsonPropertyName("Value")]
            public double Value { get; set; }
        }

        //Для 12 часов
        public class Weather12H
        {
            [JsonPropertyName("DateTime")]
            public string? DateTime { get; set; }

            [JsonPropertyName("Temperature")]
            public Temperature12H Temperature { get; set; } = new Temperature12H();

            [JsonPropertyName("IconPhrase")]
            public string? IconPhrase { get; set; }
        }

        public class Temperature12H
        {
            [JsonPropertyName("Value")]
            public double Value { get; set; }
        }
    }
}
