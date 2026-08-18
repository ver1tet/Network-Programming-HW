using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UDP_Chat
{
    public partial class Form1 : Form
    {
        private UdpClient udpClient;
        private int localPort = 5005;
        private IPAddress currentGroup;
        private string username;
        private Dictionary<string, string> chatHistories = new Dictionary<string, string>();
        
        private ComboBox cmbChats;
        private TextBox txtChat;
        private TextBox txtMessage;
        private Button btnSend;
        private TextBox txtUsername;

        private Dictionary<string, string> chatGroups = new Dictionary<string, string>
        {
            { "Загальний чат", "239.0.0.1" },
            { "Робота", "239.0.0.2" },
            { "Флуд", "239.0.0.3" }
        };

        public Form1()
        {
            InitializeComponent();
            foreach (var key in chatGroups.Keys) chatHistories[key] = "";
            currentGroup = IPAddress.Parse(chatGroups["Загальний чат"]);
            udpClient = new UdpClient(localPort);
            udpClient.JoinMulticastGroup(currentGroup);
            _ = ReceiveMessagesAsync();
        }

        private void InitializeComponent()
        {
            this.Text = "UDP Чат (Кімнати)";
            this.Size = new Size(450, 400);

            Label lbl1 = new Label() { Text = "Ім'я:", Location = new Point(10, 10), Width = 40 };
            txtUsername = new TextBox() { Location = new Point(50, 8), Width = 100, Text = "User" + new Random().Next(100, 999) };

            Label lbl2 = new Label() { Text = "Кімната:", Location = new Point(160, 10), Width = 55 };
            cmbChats = new ComboBox() { Location = new Point(220, 8), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var key in chatGroups.Keys) cmbChats.Items.Add(key);
            cmbChats.SelectedIndex = 0;
            cmbChats.SelectedIndexChanged += CmbChats_SelectedIndexChanged;

            txtChat = new TextBox() { Location = new Point(10, 40), Size = new Size(410, 250), Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };

            txtMessage = new TextBox() { Location = new Point(10, 300), Width = 310 };
            btnSend = new Button() { Location = new Point(330, 298), Width = 90, Text = "Надіслати" };
            btnSend.Click += BtnSend_Click;

            this.Controls.Add(lbl1);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lbl2);
            this.Controls.Add(cmbChats);
            this.Controls.Add(txtChat);
            this.Controls.Add(txtMessage);
            this.Controls.Add(btnSend);
        }

        private void CmbChats_SelectedIndexChanged(object sender, EventArgs e)
        {
            string oldRoom = GetRoomByIp(currentGroup.ToString());
            if (oldRoom != null) chatHistories[oldRoom] = txtChat.Text;

            udpClient.DropMulticastGroup(currentGroup);
            
            string selectedChat = cmbChats.SelectedItem.ToString();
            currentGroup = IPAddress.Parse(chatGroups[selectedChat]);
            udpClient.JoinMulticastGroup(currentGroup);

            txtChat.Text = chatHistories[selectedChat];
        }

        private string GetRoomByIp(string ip)
        {
            foreach (var kvp in chatGroups)
            {
                if (kvp.Value == ip) return kvp.Key;
            }
            return null;
        }

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text)) return;
            string msg = $"[{txtUsername.Text}]: {txtMessage.Text}";
            byte[] data = Encoding.UTF8.GetBytes(msg);
            IPEndPoint ep = new IPEndPoint(currentGroup, localPort);
            await udpClient.SendAsync(data, data.Length, ep);
            txtMessage.Clear();
        }

        private async Task ReceiveMessagesAsync()
        {
            try
            {
                while (true)
                {
                    var result = await udpClient.ReceiveAsync();
                    string msg = Encoding.UTF8.GetString(result.Buffer);
                    
                    // Always append to current chat for simplicity
                    this.Invoke((MethodInvoker)delegate {
                        txtChat.AppendText(msg + Environment.NewLine);
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка прийому: " + ex.Message);
            }
        }
    }
}
