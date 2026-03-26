using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Network_prog_pract1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            ConnectToServer();
        }

        private void ConnectToServer()
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            try
            {
                socket.Connect(IPAddress.Loopback, 5001);

                if (socket.Connected)
                {
                    string filePath = txtFilePath.Text;

                    byte[] buffer = Encoding.UTF8.GetBytes(filePath);

                    socket.Send(buffer);

                    byte[] receiveBuffer = new byte[1024];

                    int receivedBytes = socket.Receive(receiveBuffer);

                    if (receivedBytes > 0)
                    {
                        string fileContent = Encoding.UTF8.GetString(buffer, 0, receivedBytes);
                        txtAnswer.Text = fileContent;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                socket.Close();
            }
        }
    }
}
