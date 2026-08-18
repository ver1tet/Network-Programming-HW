using System;
using System.Drawing;
using System.Net.Http;
using System.Windows.Forms;

namespace HTTP_Client
{
    public partial class Form1 : Form
    {
        private TextBox txtUrl;
        private Button btnSend;
        private TextBox txtResult;
        private static readonly HttpClient client = new HttpClient();

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "HTTP Клієнт";
            this.Size = new Size(600, 500);

            Label lbl = new Label() { Text = "URI:", Location = new Point(10, 15), Width = 30 };
            txtUrl = new TextBox() { Location = new Point(50, 12), Width = 400, Text = "https://example.com" };
            
            btnSend = new Button() { Text = "Надіслати", Location = new Point(460, 10), Width = 100 };
            btnSend.Click += BtnSend_Click;

            txtResult = new TextBox() 
            { 
                Location = new Point(10, 40), 
                Size = new Size(560, 400), 
                Multiline = true, 
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true
            };

            this.Controls.Add(lbl);
            this.Controls.Add(txtUrl);
            this.Controls.Add(btnSend);
            this.Controls.Add(txtResult);
        }

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text;
            if (string.IsNullOrWhiteSpace(url))
            {
                MessageBox.Show("Будь ласка, введіть URI.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                url = "http://" + url;
            }

            btnSend.Enabled = false;
            txtResult.Text = "Завантаження...";

            try
            {
                string responseBody = await client.GetStringAsync(url);
                txtResult.Text = responseBody;
            }
            catch (Exception ex)
            {
                txtResult.Clear();
                MessageBox.Show($"Сталася помилка при виконанні запиту:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
            }
        }
    }
}
