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
        static List<TcpClient> clients = new List<TcpClient>();
        static object syncLock = new object();

        static async Task Main(string[] args)
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 5007);
            listener.Start();
            Console.WriteLine("Корпоративний сервер повідомлень запущено (порт 5007).");
            
            _ = AcceptClientsAsync(listener);

            while (true)
            {
                Console.WriteLine("Введіть повідомлення для розсилки (або 'exit' для виходу):");
                string msg = Console.ReadLine();
                if (msg?.ToLower() == "exit") break;
                if (!string.IsNullOrWhiteSpace(msg))
                {
                    await BroadcastMessageAsync($"[АДМІНІСТРАТОР]: {msg}");
                }
            }
        }

        static async Task AcceptClientsAsync(TcpListener listener)
        {
            while (true)
            {
                try
                {
                    TcpClient client = await listener.AcceptTcpClientAsync();
                    lock (syncLock)
                    {
                        clients.Add(client);
                    }
                    Console.WriteLine($"\n[Система] Новий клієнт підключився: {client.Client.RemoteEndPoint}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Помилка підключення: " + ex.Message);
                }
            }
        }

        static async Task BroadcastMessageAsync(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            List<TcpClient> disconnected = new List<TcpClient>();

            lock (syncLock)
            {
                foreach (var client in clients)
                {
                    try
                    {
                        client.GetStream().Write(data, 0, data.Length);
                    }
                    catch
                    {
                        disconnected.Add(client);
                    }
                }

                foreach (var c in disconnected)
                {
                    clients.Remove(c);
                    c.Close();
                }
            }
            await Task.CompletedTask;
            Console.WriteLine($"[Система] Повідомлення надіслано {clients.Count} клієнтам.");
        }
    }
}
