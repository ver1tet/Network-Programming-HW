using System;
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
        
        private TextBox txtUsername;
        private TextBox txtMessage;
        private TextBox txtChat;
        private Button btnConnect;
        private Button btnSend;
        private Button btnRefresh;

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Асинхронний Чат";
            this.Size = new Size(400, 400);

            txtUsername = new TextBox() { Location = new Point(10, 10), Width = 150, Text = "User" + new Random().Next(100, 999) };
            btnConnect = new Button() { Location = new Point(170, 8), Text = "Підключитись" };
            btnConnect.Click += BtnConnect_Click;

            txtChat = new TextBox() { Location = new Point(10, 40), Size = new Size(360, 250), Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };

            txtMessage = new TextBox() { Location = new Point(10, 300), Width = 280, Enabled = false };
            btnSend = new Button() { Location = new Point(300, 298), Text = "Надіслати", Enabled = false };
            btnSend.Click += BtnSend_Click;

            btnRefresh = new Button() { Location = new Point(10, 330), Width = 360, Text = "Оновити", Enabled = false };
            btnRefresh.Click += BtnRefresh_Click;

            this.Controls.Add(txtUsername);
            this.Controls.Add(btnConnect);
            this.Controls.Add(txtChat);
            this.Controls.Add(txtMessage);
            this.Controls.Add(btnSend);
            this.Controls.Add(btnRefresh);
        }

        private async void BtnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                client = new TcpClient();
                await client.ConnectAsync("127.0.0.1", 5002);
                stream = client.GetStream();

                byte[] userBytes = Encoding.UTF8.GetBytes(txtUsername.Text);
                await stream.WriteAsync(userBytes, 0, userBytes.Length);

                btnConnect.Enabled = false;
                txtUsername.Enabled = false;
                btnSend.Enabled = true;
                txtMessage.Enabled = true;
                btnRefresh.Enabled = true;

                await RequestMessagesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення: " + ex.Message);
            }
        }

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text)) return;
            try
            {
                string msg = "MSG|" + txtMessage.Text;
                byte[] data = Encoding.UTF8.GetBytes(msg);
                await stream.WriteAsync(data, 0, data.Length);
                txtMessage.Clear();
                await RequestMessagesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private async void BtnRefresh_Click(object sender, EventArgs e)
        {
            await RequestMessagesAsync();
        }

        private async Task RequestMessagesAsync()
        {
            try
            {
                string req = "GET_MESSAGES";
                byte[] data = Encoding.UTF8.GetBytes(req);
                await stream.WriteAsync(data, 0, data.Length);

                byte[] buffer = new byte[8192];
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                txtChat.Text = response;
                txtChat.SelectionStart = txtChat.Text.Length;
                txtChat.ScrollToCaret();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка оновлення: " + ex.Message);
            }
        }
    }
}
