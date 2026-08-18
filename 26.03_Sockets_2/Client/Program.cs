using System;
using System.Net.Sockets;
using System.Text;

namespace Client
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Реєстрація нового користувача (з валідацією) ===");
            Console.Write("Введіть юзернейм: ");
            string username = Console.ReadLine();

            Console.Write("Введіть пароль: ");
            string password = Console.ReadLine();

            try
            {
                using (TcpClient client = new TcpClient("127.0.0.1", 5001))
                using (NetworkStream stream = client.GetStream())
                {
                    string data = $"{username}|{password}";
                    byte[] dataBytes = Encoding.UTF8.GetBytes(data);

                    stream.Write(dataBytes, 0, dataBytes.Length);
                    Console.WriteLine("Дані відправлено на сервер...");

                    byte[] responseBuffer = new byte[1024];
                    int bytesRead = stream.Read(responseBuffer, 0, responseBuffer.Length);
                    string response = Encoding.UTF8.GetString(responseBuffer, 0, bytesRead);

                    Console.WriteLine($"\nВідповідь сервера: {response}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка підключення до сервера: {ex.Message}");
            }
        }
    }
}
