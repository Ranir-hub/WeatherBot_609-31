using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using WeatherBot;
using static WeatherBot.JsonStructure;


Weather weather = new Weather();
string weatherTime = "";
WeatherNow weatherNow = null;
List<Weather12H> weather12 = null;
string cityPrev = "";

using var cts = new CancellationTokenSource();

var bot = new TelegramBotClient("8113331167:AAEOsIFMLz7kjBU3NA4kVYx_YHAxZxr5vmg", cancellationToken: cts.Token);
var me = await bot.GetMe();
bot.OnMessage += OnMessage;

Console.WriteLine($"@{me.Username} is running... Press Enter to terminate");
Console.ReadLine();
cts.Cancel();
async Task OnMessage(Message msg, UpdateType type)
{
    if (msg.Text == "/start")
    {
        await bot.SendMessage(msg.Chat, "Привет!\n" +
            "Напиши /weather <Город> и я отправлю тебе текущую погоду\n" +
            "Напиши /weather12 <Город> и я отправлю тебе прогноз на следующие 12 часов");
    }
    else if (msg.Text.StartsWith("/weather12 "))
    {
        var city = msg.Text.Replace("/weather12 ", "");

        if (DateTime.Now.ToString("yyyy-MM-ddTHH:mm") != weatherTime || city != cityPrev || weather12 == null)
        {
            weather12 = await weather.GetWeather12H(city);
        }

        if (weather12 == null || city == "")
        {
            await bot.SendMessage(msg.Chat, "Ошибка! Я не знаю такой город");
        }
        else
        {
            string weatherAnswer = "";
            for (int i = 0; i < 12; i++)
            {
                weatherAnswer += "Температура в " + weather12[i].DateTime[11..13] + ":" + weather12[i].DateTime[14..16] +
                    " - " + Math.Round((5.0 / 9.0 * (weather12[i].Temperature.Value - 32))) + "°C " + weather12[i].IconPhrase + "\n";
            } 
            await bot.SendMessage(msg.Chat, $"{city}\n" + weatherAnswer);

        }
        weatherTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm");
        cityPrev = city;
    }
    else if (msg.Text.StartsWith("/weather "))
    {
        var city = msg.Text.Replace("/weather ", "");

        if (DateTime.Now.ToString("yyyy-MM-ddTHH:mm") != weatherTime || city != cityPrev || weatherNow == null)
        {
            weatherNow = await weather.GetWeatherNow(city);
        }

        if (weatherNow == null)
        {
            await bot.SendMessage(msg.Chat, "Ошибка! Я не знаю такой город");
        }
        else
        {
            await bot.SendMessage(msg.Chat, $"{city}\n{weatherNow.WeatherText}\n" +
                $"Температура: {weatherNow.Temperature.Metric.Value}°C\n");
        }
        weatherTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm");
        cityPrev = city;
    }
    else
    {
        await bot.SendMessage(msg.Chat, "Ошибка!");
    }
    Console.WriteLine($"Received {type} '{msg.Text}' in {msg.Chat}");
}