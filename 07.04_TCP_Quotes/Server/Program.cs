using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    class Program
    {
        static string[] quotes = {
            "Програмування - це мистецтво.",
            "Працює - не чіпай.",
            "Якщо код можна написати, його можна і зламати.",
            "Кожен день - це новий баг.",
            "Спочатку подумай, потім пиши код."
        };

        static async Task Main(string[] args)
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 5004);
            listener.Start();
            LogToFile("Сервер запущено.");
            Console.WriteLine("Сервер цитат запущено на порту 5004...");

            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                _ = HandleClientAsync(client);
            }
        }

        static async Task HandleClientAsync(TcpClient client)
        {
            string ep = client.Client.RemoteEndPoint.ToString();
            LogToFile($"[{ep}] Підключився ({DateTime.Now})");
            Console.WriteLine($"Клієнт {ep} підключився.");

            try
            {
                using (NetworkStream stream = client.GetStream())
                {
                    byte[] buffer = new byte[1024];
                    Random rnd = new Random();

                    while (true)
                    {
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        if (bytesRead == 0) break; // Відключився

                        string request = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();
                        if (request == "GET_QUOTE")
                        {
                            string quote = quotes[rnd.Next(quotes.Length)];
                            LogToFile($"[{ep}] Запит цитати ({DateTime.Now}): {quote}");
                            
                            byte[] responseBytes = Encoding.UTF8.GetBytes(quote);
                            await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка клієнта {ep}: {ex.Message}");
            }
            finally
            {
                LogToFile($"[{ep}] Відключився ({DateTime.Now})");
                Console.WriteLine($"Клієнт {ep} відключився.");
                client.Close();
            }
        }

        static void LogToFile(string msg)
        {
            lock (quotes) // reuse some lock
            {
                File.AppendAllText("server_log.txt", msg + Environment.NewLine);
            }
        }
    }
}
