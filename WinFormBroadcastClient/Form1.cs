using System.Net.Sockets;
using System.Net;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WinFormBroadcastClient
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Text = string.Empty;
            textBox1.Text = string.Empty;
            Task.Run(Receive);
        }
        void Receive()
        {
            var port = 5000;
            var udpClient = new UdpClient(port);
            var endpoint = new IPEndPoint(IPAddress.Any, port);

            while (true)
            {
                byte[] receivedBytes = udpClient.Receive(ref endpoint);
                var message = System.Text.Encoding.UTF8.GetString(receivedBytes);

                //Console.WriteLine($"Received: {message}");

                label1.Invoke(() =>
                {
                    label1.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                });
                textBox1.Invoke(() =>
                {
                    textBox1.Text = message;
                });

            }

        }
    }
}
