using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace Network
{
    internal class MyClient
    {
        // 통신 소켓
        private Socket client;
        public Action<string> RecvDataDel = null;

        #region 생성처리 ( Socket 생성 )
        public MyClient()
        {
            InitClient();
        }
        private void InitClient()
        {
            try
            {
                client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region 소멸처리
        ~MyClient()
        {
            Dispose();
        }
        public void Dispose()
        {
            client.Close();
            client.Dispose();

            GC.SuppressFinalize(this);
        }
        #endregion

        #region 클라이언트 동작( connect )
        public void Start(string ip, int port)
        {
            try
            {
                IPEndPoint ipep = new IPEndPoint(IPAddress.Parse(ip), port);
                client.Connect(ipep);

                //Thread thread = new Thread(RecvThread);
                //thread.IsBackground = true;
                //thread.Start();

                Console.WriteLine("클라이언트 연결 성공");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void RecvThread()
        {
            byte[] data = new byte[1024];
            try
            {
                while (true)
                {
                    string msg = string.Empty;
                    RecvData(client, out msg);
                    if (RecvDataDel != null)
                        RecvDataDel(msg);

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                this.Dispose();
            }
        }
        #endregion


        #region 가변데이터 처리를 위한 송수신
        public void SendData(string msg)
        {
            byte[] data = Encoding.Default.GetBytes(msg);
            SendData(client, data);
        }

        public void RecvData(out string msg)
        {
            byte[] data = null;
            ReceiveData(client, out data);   //**********************************
            msg = Encoding.Default.GetString(data);
        }


        public void RecvData(Socket sock, out string msg)
        {
            byte[] data = null;
            ReceiveData(sock, out data);
            msg = Encoding.Default.GetString(data);
        }

        private void SendData(Socket sock, byte[] data)
        {
            try
            {
                int size = data.Length;        // 보낼 크기
                int total = 0;                  // 보낸 크기의 합
                int left_data = size;
                int send_data = 0;                  // 실제 보낼 크기

                // 1. [고정크기(헤더)] 전송할 데이터의 크기 전달
                byte[] data_size = new byte[4];
                data_size = BitConverter.GetBytes(size);
                send_data = sock.Send(data_size);

                // 2. [가변크기(데이터)] 실제 데이터 전송
                while (total < size)
                {
                    send_data = sock.Send(data, total, left_data, SocketFlags.None);
                    total += send_data;
                    left_data -= send_data;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);    
            }
        }
        private void ReceiveData(Socket sock, out byte[] data)
        {
            try
            {
                int total = 0;
                int size = 0;      // 실제 받아야할 데이터의 크기
                int left_data = 0;      // 남은 데이터
                int recv_data = 0;

                // 1. [고정크기(헤더)] 수신할 데이터 크기 획득
                byte[] data_size = new byte[4];
                recv_data = sock.Receive(data_size, 0, 4, SocketFlags.None);
                size = BitConverter.ToInt32(data_size, 0);
                left_data = size;

                data = new byte[size];

                // 2. [가변크기(데이터)] 실제 데이터 수신
                while (total < size)
                {
                    recv_data = sock.Receive(data, total, left_data, 0);
                    if (recv_data == 0) break;
                    total += recv_data;
                    left_data -= recv_data;
                }
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }
        #endregion
    }
}
