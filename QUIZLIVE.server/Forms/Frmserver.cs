using System.Net;
using System;
using System.Net.Sockets;
namespace QUIZLIVE.server
{
    public partial class Frmserver : Form
    {
        TcpListener server;
        public Frmserver()
        {
            InitializeComponent();
        }

        private async void btnStartServer_Click(object sender, EventArgs e)
        {
            try
            {
                server = new TcpListener(IPAddress.Any, 5000);
                server.Start();
                txtlog.AppendText("Server dang lang nghe tren port 5000\r\n");
                while(true)
                {
                    TcpClient Client = await server.AcceptTcpClientAsync();
                    txtlog.AppendText("Co Client ket noi: " + Client.Client.RemoteEndPoint + "\r\n");
                }
            }
            catch(Exception ex)
            {
                txtlog.AppendText("Loi" + ex.Message + "\r\n");
            }
           
        }
    }
}
