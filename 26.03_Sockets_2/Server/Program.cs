using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Server
{
    class Program
    {
        static async Task Main(string[] args)
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 5001);
            listener.Start();
            Console.WriteLine("Сервер реєстрації (з валідацією) запущено на порту 5001...");

            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                _ = HandleClientAsync(client);
            }
        }

        static async Task HandleClientAsync(TcpClient client)
        {
            try
            {
                using (NetworkStream stream = client.GetStream())
                {
                    byte[] buffer = new byte[1024];
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    string data = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    Console.WriteLine($"[Сервер] Отримано дані: {data}");
                    string[] parts = data.Split('|');

                    if (parts.Length == 2)
                    {
                        string username = parts[0];
                        string password = parts[1];

                        string validationError = await ValidateAsync(username, password);

                        if (validationError == null)
                        {
                            string dbFile = "users_db.txt";
                            await File.AppendAllTextAsync(dbFile, $"{username}:{password}\n");
                            
                            await SendResponseAsync(stream, "Реєстрація успішна!");
                            Console.WriteLine($"[Сервер] Користувач {username} зареєстрований.");
                        }
                        else
                        {
                            await SendResponseAsync(stream, $"Помилка реєстрації: {validationError}");
                            Console.WriteLine($"[Сервер] Відмовлено: {validationError}");
                        }
                    }
                    else
                    {
                        await SendResponseAsync(stream, "Помилка формату даних!");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Сервер] Помилка: {ex.Message}");
            }
            finally
            {
                client.Close();
            }
        }

        static async Task<string> ValidateAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username)) return "Юзернейм не може бути порожнім";
            if (string.IsNullOrWhiteSpace(password)) return "Пароль не може бути порожнім";

            // Перевірка на унікальність
            string dbFile = "users_db.txt";
            if (File.Exists(dbFile))
            {
                var lines = await File.ReadAllLinesAsync(dbFile);
                foreach (var line in lines)
                {
                    var parts = line.Split(':');
                    if (parts.Length > 0 && parts[0] == username)
                    {
                        return "Цей юзернейм вже зайнятий";
                    }
                }
            }

            // Валідація пароля
            if (password.Length <= 6) return "Пароль має бути більше 6 символів";
            if (!password.Any(char.IsUpper)) return "Пароль має містити велику літеру";
            if (!password.Any(char.IsLower)) return "Пароль має містити малу літеру";
            if (!password.Any(char.IsDigit)) return "Пароль має містити цифру";
            if (!Regex.IsMatch(password, @"[!@#$%^&*()_+=\[{\]};:<>|./?,-]")) return "Пароль має містити спец. символ";

            return null; // All good
        }

        static async Task SendResponseAsync(NetworkStream stream, string response)
        {
            byte[] responseBytes = Encoding.UTF8.GetBytes(response);
            await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
        }
    }
}
