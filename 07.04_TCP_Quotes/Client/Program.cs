using System;
using System.Net.Sockets;
using System.Text;

namespace Client
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Клієнт генератора цитат ===");

            try
            {
                using (TcpClient client = new TcpClient("127.0.0.1", 5004))
                using (NetworkStream stream = client.GetStream())
                {
                    Console.WriteLine("Підключено до сервера.");
                    while (true)
                    {
                        Console.WriteLine("Натисніть Enter, щоб отримати цитату, або введіть 'exit' для виходу:");
                        string input = Console.ReadLine();
                        
                        if (input.ToLower() == "exit") break;

                        string req = "GET_QUOTE";
                        byte[] reqBytes = Encoding.UTF8.GetBytes(req);
                        stream.Write(reqBytes, 0, reqBytes.Length);

                        byte[] buffer = new byte[4096];
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        string quote = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                        Console.WriteLine($"\n[Цитата]: {quote}\n");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            Console.WriteLine("Відключено.");
        }
    }
}
