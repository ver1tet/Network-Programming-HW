using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Server
{
    public class ClientInfo
    {
        public TcpClient Tcp { get; set; }
        public HashSet<string> Subscriptions { get; set; } = new HashSet<string>();
    }

    public partial class Form1 : Form
    {
        private TcpListener listener;
        private List<ClientInfo> clients = new List<ClientInfo>();
        private object syncLock = new object();

        private ComboBox cmbCategory;
        private TextBox txtMessage;
        private Button btnSend;
        private TextBox txtLog;

        public Form1()
        {
            InitializeComponent();
            listener = new TcpListener(IPAddress.Any, 5008);
            listener.Start();
            Log("Сервер маршрутизації запущено на порту 5008...");
            _ = AcceptClientsAsync();
        }

        private void InitializeComponent()
        {
            this.Text = "Сервер Повідомлень";
            this.Size = new Size(400, 300);

            Label lbl = new Label() { Text = "Категорія:", Location = new Point(10, 10), Width = 70 };
            cmbCategory = new ComboBox() { Location = new Point(80, 8), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCategory.Items.AddRange(new string[] { "Новина", "Нагадування", "Розважальне", "Екстрене" });
            cmbCategory.SelectedIndex = 0;

            txtMessage = new TextBox() { Location = new Point(10, 40), Width = 280 };
            btnSend = new Button() { Location = new Point(300, 38), Text = "Надіслати" };
            btnSend.Click += BtnSend_Click;

            txtLog = new TextBox() { Location = new Point(10, 70), Size = new Size(360, 180), Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };

            this.Controls.Add(lbl);
            this.Controls.Add(cmbCategory);
            this.Controls.Add(txtMessage);
            this.Controls.Add(btnSend);
            this.Controls.Add(txtLog);
        }

        private async Task AcceptClientsAsync()
        {
            while (true)
            {
                try
                {
                    TcpClient tcp = await listener.AcceptTcpClientAsync();
                    ClientInfo info = new ClientInfo { Tcp = tcp };
                    lock (syncLock) clients.Add(info);
                    Log($"Клієнт {tcp.Client.RemoteEndPoint} підключився.");
                    _ = HandleClientAsync(info);
                }
                catch { }
            }
        }

        private async Task HandleClientAsync(ClientInfo info)
        {
            byte[] buffer = new byte[1024];
            try
            {
                using (NetworkStream stream = info.Tcp.GetStream())
                {
                    while (true)
                    {
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        if (bytesRead == 0) break;

                        string data = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        if (data.StartsWith("SUB|"))
                        {
                            string[] subs = data.Substring(4).Split(',');
                            lock (syncLock)
                            {
                                info.Subscriptions.Clear();
                                foreach (var s in subs) info.Subscriptions.Add(s.Trim());
                            }
                            Log($"Клієнт {info.Tcp.Client.RemoteEndPoint} оновив підписки.");
                        }
                    }
                }
            }
            catch { }
            finally
            {
                lock (syncLock) clients.Remove(info);
                Log($"Клієнт {info.Tcp.Client.RemoteEndPoint} відключився.");
                info.Tcp.Close();
            }
        }

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text)) return;

            string category = cmbCategory.SelectedItem.ToString();
            string payload = $"{category}|{txtMessage.Text}";
            byte[] data = Encoding.UTF8.GetBytes(payload);

            List<ClientInfo> disconnected = new List<ClientInfo>();
            int count = 0;

            lock (syncLock)
            {
                foreach (var info in clients)
                {
                    if (category == "Екстрене" || info.Subscriptions.Contains(category))
                    {
                        try
                        {
                            info.Tcp.GetStream().Write(data, 0, data.Length);
                            count++;
                        }
                        catch
                        {
                            disconnected.Add(info);
                        }
                    }
                }

                foreach (var d in disconnected)
                {
                    clients.Remove(d);
                    d.Tcp.Close();
                }
            }

            Log($"Відправлено ({category}) {count} клієнтам.");
            txtMessage.Clear();
        }

        private void Log(string msg)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string>(Log), msg);
                return;
            }
            txtLog.AppendText(msg + Environment.NewLine);
        }
    }
}
