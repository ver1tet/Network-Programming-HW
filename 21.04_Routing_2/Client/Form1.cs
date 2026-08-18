using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client
{
    public partial class Form1 : Form
    {
        private TcpClient client;
        private NetworkStream stream;
        
        private CheckBox chkNews;
        private CheckBox chkReminders;
        private CheckBox chkFun;
        private Button btnConnect;
        private Button btnUpdateSubs;
        private TextBox txtMessages;

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Клієнт Повідомлень";
            this.Size = new Size(400, 350);

            GroupBox gb = new GroupBox() { Text = "Підписки", Location = new Point(10, 10), Size = new Size(360, 50) };
            chkNews = new CheckBox() { Text = "Новина", Location = new Point(10, 20), Checked = true };
            chkReminders = new CheckBox() { Text = "Нагадування", Location = new Point(100, 20) };
            chkFun = new CheckBox() { Text = "Розважальне", Location = new Point(220, 20) };
            gb.Controls.Add(chkNews);
            gb.Controls.Add(chkReminders);
            gb.Controls.Add(chkFun);

            btnConnect = new Button() { Text = "Підключитись", Location = new Point(10, 70), Width = 175 };
            btnConnect.Click += BtnConnect_Click;

            btnUpdateSubs = new Button() { Text = "Оновити підписки", Location = new Point(195, 70), Width = 175, Enabled = false };
            btnUpdateSubs.Click += BtnUpdateSubs_Click;

            txtMessages = new TextBox() { Location = new Point(10, 100), Size = new Size(360, 200), Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };

            this.Controls.Add(gb);
            this.Controls.Add(btnConnect);
            this.Controls.Add(btnUpdateSubs);
            this.Controls.Add(txtMessages);
        }

        private async void BtnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                client = new TcpClient();
                await client.ConnectAsync("127.0.0.1", 5008);
                stream = client.GetStream();

                btnConnect.Enabled = false;
                btnUpdateSubs.Enabled = true;

                SendSubscriptions();
                _ = ListenForMessagesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення: " + ex.Message);
            }
        }

        private void BtnUpdateSubs_Click(object sender, EventArgs e)
        {
            SendSubscriptions();
        }

        private void SendSubscriptions()
        {
            if (stream == null) return;
            List<string> subs = new List<string>();
            if (chkNews.Checked) subs.Add("Новина");
            if (chkReminders.Checked) subs.Add("Нагадування");
            if (chkFun.Checked) subs.Add("Розважальне");

            string payload = "SUB|" + string.Join(",", subs);
            byte[] data = Encoding.UTF8.GetBytes(payload);
            stream.Write(data, 0, data.Length);
            Log("Система: Підписки оновлено.");
        }

        private async Task ListenForMessagesAsync()
        {
            byte[] buffer = new byte[4096];
            try
            {
                while (true)
                {
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string data = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    string[] parts = data.Split(new char[] { '|' }, 2);
                    if (parts.Length == 2)
                    {
                        string cat = parts[0];
                        string msg = parts[1];
                        Log($"[{cat}]: {msg}");
                    }
                }
            }
            catch { }
            Log("Система: З'єднання закрито.");
        }

        private void Log(string msg)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string>(Log), msg);
                return;
            }
            txtMessages.AppendText(msg + Environment.NewLine);
        }
    }
}
