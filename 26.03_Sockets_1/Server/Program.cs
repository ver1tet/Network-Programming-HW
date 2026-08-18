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
        static async Task Main(string[] args)
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 5000);
            listener.Start();
            Console.WriteLine("Сервер реєстрації запущено на порту 5000...");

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

                        // Запис в імпровізовану БД
                        string dbFile = "users_db.txt";
                        await File.AppendAllTextAsync(dbFile, $"{username}:{password}\n");
                        
                        string response = "Реєстрація успішна!";
                        byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                        await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
                        Console.WriteLine($"[Сервер] Користувач {username} зареєстрований.");
                    }
                    else
                    {
                        string response = "Помилка формату даних!";
                        byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                        await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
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
    }
}
