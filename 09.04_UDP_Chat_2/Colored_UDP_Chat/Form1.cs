using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Colored_UDP_Chat
{
    public partial class Form1 : Form
    {
        private UdpClient udpClient;
        private int localPort = 5006;
        private IPAddress currentGroup;
        
        private ComboBox cmbColors;
        private RichTextBox rtfChat;
        private TextBox txtMessage;
        private Button btnSend;
        private TextBox txtUsername;

        private Color[] availableColors = { Color.Black, Color.Red, Color.Blue, Color.Green, Color.Purple, Color.DarkOrange };

        public Form1()
        {
            InitializeComponent();
            currentGroup = IPAddress.Parse("239.0.0.10");
            udpClient = new UdpClient(localPort);
            udpClient.JoinMulticastGroup(currentGroup);
            _ = ReceiveMessagesAsync();
        }

        private void InitializeComponent()
        {
            this.Text = "UDP Кольоровий Чат";
            this.Size = new Size(450, 400);

            Label lbl1 = new Label() { Text = "Ім'я:", Location = new Point(10, 10), Width = 40 };
            txtUsername = new TextBox() { Location = new Point(50, 8), Width = 100, Text = "User" + new Random().Next(100, 999) };

            Label lbl2 = new Label() { Text = "Колір:", Location = new Point(160, 10), Width = 40 };
            cmbColors = new ComboBox() { Location = new Point(200, 8), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbColors.Items.AddRange(new string[] { "Black", "Red", "Blue", "Green", "Purple", "DarkOrange" });
            cmbColors.SelectedIndex = 0;

            rtfChat = new RichTextBox() { Location = new Point(10, 40), Size = new Size(410, 250), ReadOnly = true, ScrollBars = RichTextBoxScrollBars.Vertical };

            txtMessage = new TextBox() { Location = new Point(10, 300), Width = 310 };
            btnSend = new Button() { Location = new Point(330, 298), Width = 90, Text = "Надіслати" };
            btnSend.Click += BtnSend_Click;

            this.Controls.Add(lbl1);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lbl2);
            this.Controls.Add(cmbColors);
            this.Controls.Add(rtfChat);
            this.Controls.Add(txtMessage);
            this.Controls.Add(btnSend);
        }

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text)) return;
            
            string colorName = cmbColors.SelectedItem.ToString();
            string msg = $"{colorName}|[{txtUsername.Text}]: {txtMessage.Text}";
            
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
                    
                    this.Invoke((MethodInvoker)delegate {
                        int splitIndex = msg.IndexOf('|');
                        if (splitIndex > 0)
                        {
                            string colorName = msg.Substring(0, splitIndex);
                            string actualMessage = msg.Substring(splitIndex + 1);
                            
                            Color c = Color.Black;
                            try { c = Color.FromName(colorName); } catch { }

                            AppendColoredText(actualMessage + Environment.NewLine, c);
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка прийому: " + ex.Message);
            }
        }

        private void AppendColoredText(string text, Color color)
        {
            rtfChat.SelectionStart = rtfChat.TextLength;
            rtfChat.SelectionLength = 0;
            rtfChat.SelectionColor = color;
            rtfChat.AppendText(text);
            rtfChat.SelectionColor = rtfChat.ForeColor;
            rtfChat.ScrollToCaret();
        }
    }
}
