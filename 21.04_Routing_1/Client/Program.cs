using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Client
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Клієнт корпоративних повідомлень ===");
            try
            {
                using (TcpClient client = new TcpClient("127.0.0.1", 5007))
                using (NetworkStream stream = client.GetStream())
                {
                    Console.WriteLine("Підключено до сервера. Очікування повідомлень...");
                    byte[] buffer = new byte[4096];

                    while (true)
                    {
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        if (bytesRead == 0)
                        {
                            Console.WriteLine("Сервер розірвав з'єднання.");
                            break;
                        }

                        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        Console.WriteLine($"\n{message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            Console.WriteLine("Натисніть Enter для виходу...");
            Console.ReadLine();
        }
    }
}
