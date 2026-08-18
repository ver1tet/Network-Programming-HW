using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client
{
    public partial class Form1 : Form
    {
        private UdpClient udpClient;
        private IPEndPoint serverEp;
        private TextBox txtGuess;
        private TextBox txtLog;
        private Button btnSend;

        public Form1()
        {
            InitializeComponent();
            udpClient = new UdpClient();
            serverEp = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 5003);
            _ = ListenForMessages();
        }

        private void InitializeComponent()
        {
            this.Text = "Хто перший вгадає (UDP)";
            this.Size = new Size(300, 300);

            Label lbl = new Label() { Text = "Введіть число (1-100):", Location = new Point(10, 10), Width = 150 };
            txtGuess = new TextBox() { Location = new Point(10, 30), Width = 100 };
            btnSend = new Button() { Text = "Відправити", Location = new Point(120, 28) };
            btnSend.Click += BtnSend_Click;

            txtLog = new TextBox() { Location = new Point(10, 60), Size = new Size(260, 180), Multiline = true, ReadOnly = true };

            this.Controls.Add(lbl);
            this.Controls.Add(txtGuess);
            this.Controls.Add(btnSend);
            this.Controls.Add(txtLog);
        }

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtGuess.Text, out int guess))
            {
                byte[] data = Encoding.UTF8.GetBytes(guess.ToString());
                await udpClient.SendAsync(data, data.Length, serverEp);
                Log($"Ви: {guess}");
                txtGuess.Clear();
            }
            else
            {
                MessageBox.Show("Введіть коректне число!");
            }
        }

        private async Task ListenForMessages()
        {
            try
            {
                while (true)
                {
                    var result = await udpClient.ReceiveAsync();
                    string response = Encoding.UTF8.GetString(result.Buffer);
                    
                    if (response.StartsWith("WIN|"))
                    {
                        Log("ГРА ЗАКІНЧЕНА: " + response.Substring(4));
                        this.Invoke((MethodInvoker)delegate {
                            btnSend.Enabled = false;
                        });
                        break;
                    }
                    else
                    {
                        Log($"Сервер: {response}");
                    }
                }
            }
            catch (Exception ex)
            {
                Log($"Помилка: {ex.Message}");
            }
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
