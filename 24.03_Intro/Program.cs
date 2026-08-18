using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Intro_24_03
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Вступ до мережевого програмування ===");
            Console.Write("Введіть адресу сайту (наприклад, https://example.com): ");
            string url = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(url))
            {
                Console.WriteLine("Адреса не може бути порожньою.");
                return;
            }

            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                url = "https://" + url;
            }

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    Console.WriteLine($"\nВиконуємо запит до {url}...");
                    string responseBody = await client.GetStringAsync(url);
                    
                    Console.WriteLine("\n--- Отриманий HTML код ---");
                    // Виводимо перші 1000 символів, щоб не засмічувати консоль, якщо код великий
                    if (responseBody.Length > 1000)
                    {
                        Console.WriteLine(responseBody.Substring(0, 1000));
                        Console.WriteLine($"\n...і ще {responseBody.Length - 1000} символів...");
                    }
                    else
                    {
                        Console.WriteLine(responseBody);
                    }
                    Console.WriteLine("--------------------------");
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"\nПомилка запиту: {e.Message}");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"\nСталася помилка: {e.Message}");
                }
            }
        }
    }
}
