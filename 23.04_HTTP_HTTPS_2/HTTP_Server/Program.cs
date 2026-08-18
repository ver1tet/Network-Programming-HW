using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HTTP_Server
{
    class Program
    {
        static async Task Main(string[] args)
        {
            HttpListener listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:8080/");
            listener.Start();
            Console.WriteLine("Сервер запущено: http://localhost:8080/");

            while (true)
            {
                HttpListenerContext context = await listener.GetContextAsync();
                _ = HandleRequestAsync(context);
            }
        }

        static async Task HandleRequestAsync(HttpListenerContext context)
        {
            HttpListenerRequest request = context.Request;
            HttpListenerResponse response = context.Response;

            string url = request.Url.AbsolutePath.TrimEnd('/');
            if (string.IsNullOrEmpty(url)) url = "/";

            byte[] buffer = null;

            Console.WriteLine($"Запит: {url}");

            if (url == "/")
            {
                response.ContentType = "text/html; charset=utf-8";
                string html = @"
                    <html><head><title>Головна сторінка</title></head>
                    <body>
                        <h1>Головна сторінка</h1>
                        <ul>
                            <li><a href='/autobiography'>Моя біографія</a></li>
                            <li><a href='/fav_countries'>Улюблені країни</a></li>
                            <li><a href='/pc_data'>Дані ПК (JSON)</a></li>
                        </ul>
                    </body></html>";
                buffer = Encoding.UTF8.GetBytes(html);
            }
            else if (url == "/autobiography")
            {
                response.ContentType = "text/html; charset=utf-8";
                string html = @"
                    <html><head><title>Біографія</title></head>
                    <body>
                        <h1>Моя біографія</h1>
                        <p>Я студент IT Step Academy. Вивчаю програмування на C#.</p>
                        <a href='/'>На головну</a>
                    </body></html>";
                buffer = Encoding.UTF8.GetBytes(html);
            }
            else if (url == "/fav_countries")
            {
                response.ContentType = "text/html; charset=utf-8";
                string html = @"
                    <html><head><title>Улюблені країни</title></head>
                    <body>
                        <h1>Улюблені країни</h1>
                        <ul>
                            <li>Україна</li>
                            <li>Японія</li>
                            <li>Норвегія</li>
                        </ul>
                        <a href='/'>На головну</a>
                    </body></html>";
                buffer = Encoding.UTF8.GetBytes(html);
            }
            else if (url == "/pc_data")
            {
                response.ContentType = "application/json; charset=utf-8";
                var pcData = new
                {
                    OS = Environment.OSVersion.ToString(),
                    MachineName = Environment.MachineName,
                    Processors = Environment.ProcessorCount,
                    Is64Bit = Environment.Is64BitOperatingSystem
                };
                string json = JsonSerializer.Serialize(pcData);
                buffer = Encoding.UTF8.GetBytes(json);
            }
            else
            {
                response.StatusCode = 404;
                response.ContentType = "text/html; charset=utf-8";
                string html = "<h1>404 Not Found</h1><a href='/'>На головну</a>";
                buffer = Encoding.UTF8.GetBytes(html);
            }

            response.ContentLength64 = buffer.Length;
            using (Stream output = response.OutputStream)
            {
                await output.WriteAsync(buffer, 0, buffer.Length);
            }
        }
    }
}
