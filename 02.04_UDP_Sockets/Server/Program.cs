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
        static HashSet<IPEndPoint> clients = new HashSet<IPEndPoint>();

        static async Task Main(string[] args)
        {
            int targetNumber = new Random().Next(1, 101);
            Console.WriteLine($"UDP Сервер запущено на порту 5003.");
            Console.WriteLine($"Загадане число: {targetNumber}");

            using (UdpClient udpServer = new UdpClient(5003))
            {
                bool gameWon = false;

                while (!gameWon)
                {
                    try
                    {
                        var result = await udpServer.ReceiveAsync();
                        string message = Encoding.UTF8.GetString(result.Buffer);
                        IPEndPoint clientEp = result.RemoteEndPoint;
                        
                        clients.Add(clientEp);

                        if (int.TryParse(message, out int guess))
                        {
                            Console.WriteLine($"[Гравець {clientEp}] спроба: {guess}");

                            if (guess == targetNumber)
                            {
                                string winMsg = $"WIN|Гравець із [{clientEp}] переміг!";
                                byte[] winBytes = Encoding.UTF8.GetBytes(winMsg);

                                foreach (var c in clients)
                                {
                                    await udpServer.SendAsync(winBytes, winBytes.Length, c);
                                }
                                
                                Console.WriteLine($"Гру завершено! Переможець: {clientEp}");
                                gameWon = true;
                            }
                            else
                            {
                                string replyMsg = guess < targetNumber ? "Занадто мало" : "Занадто багато";
                                byte[] replyBytes = Encoding.UTF8.GetBytes(replyMsg);
                                await udpServer.SendAsync(replyBytes, replyBytes.Length, clientEp);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Помилка: " + ex.Message);
                    }
                }
            }
        }
    }
}
