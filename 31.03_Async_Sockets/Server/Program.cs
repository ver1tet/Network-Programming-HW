using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    class Program
    {
        static List<string> messages = new List<string>();
        static object syncLock = new object();

        static async Task Main(string[] args)
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 5002);
            listener.Start();
            Console.WriteLine("Асинхронний чат-сервер запущено на порту 5002...");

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
                    byte[] buffer = new byte[4096];
                    
                    // Перше повідомлення - юзернейм
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    string username = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();
                    
                    string joinMsg = $"[Сервер]: Користувач {username} приєднався до чату.";
                    Console.WriteLine(joinMsg);
                    AddMessage(joinMsg);

                    while (true)
                    {
                        bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        if (bytesRead == 0) break; // Відключився

                        string data = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();
                        
                        if (data == "GET_MESSAGES")
                        {
                            string allMessages;
                            lock (syncLock)
                            {
                                allMessages = string.Join("\n", messages);
                            }
                            byte[] responseBytes = Encoding.UTF8.GetBytes(allMessages);
                            await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
                        }
                        else if (data.StartsWith("MSG|"))
                        {
                            string msg = data.Substring(4);
                            string formattedMsg = $"[{username}]: {msg}";
                            Console.WriteLine(formattedMsg);
                            AddMessage(formattedMsg);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Помилка]: {ex.Message}");
            }
            finally
            {
                client.Close();
            }
        }

        static void AddMessage(string msg)
        {
            lock (syncLock)
            {
                messages.Add(msg);
            }
        }
    }
}
