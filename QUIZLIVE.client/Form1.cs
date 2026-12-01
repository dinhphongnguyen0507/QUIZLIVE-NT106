using System.Net.Sockets;
using System.Text;
namespace QUIZLIVE.client
{
    public partial class Form1 : Form
    {
        private TcpClient client;
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                string ip = txtIP.Text.Trim();
                client = new TcpClient();
                await client.ConnectAsync(ip, 5000);
                txtlog.AppendText("Da ket noi den server thanh cong \r\n");
                TestEncoding();
            }
            catch (Exception ex)
            {
                txtlog.AppendText("Loi" + ex.Message + "\r\n");
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {

        }

        private void TestEncoding()
        {
            string message = "Xin chao Server";
            byte[] data = Encoding.UTF8.GetBytes(message);
            string result = Encoding.UTF8.GetString(data);

            MessageBox.Show(
       "Noi dung ban dau: " + message +
       "\nSo ky tu: " + message.Length +
       "\nSo byte UTF-8: " + data.Length +
       "\nNoi dung sau khi khoi phuc: " + result
   );

        }
    }
}
