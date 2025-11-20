using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace Network
{
    internal class MyServer
    {
        //대기 소켓
        private Socket server = null;

        //대기 스레드
        private Thread thread = null;

        public Action<Socket, string> RecvDataDel = null;

        //통신 소켓을 관리
        private List<Socket> sockets = new List<Socket>();

        #region 생성처리 ( Socket 생성 -> Bind -> Listen )
        public MyServer(int port = 9000)
        {
            InitSerever(port);
        }
        private void InitSerever(int port)
        {
            try
            {
                server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                IPEndPoint ipep = new IPEndPoint(IPAddress.Any, port);
                server.Bind(ipep);
                server.Listen(20);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region 소멸처리
        ~MyServer()
        {
            Dispose();
        }
        public void Dispose()
        {
            server.Close();
            server.Dispose();
            GC.SuppressFinalize(this);
        }
        #endregion

        #region 서버 동작 ( accpet )
        public Thread Start()
        {
            thread = new Thread(AcceptThread);
            thread.IsBackground = true;
            thread.Start();

            return thread;
        }

        // [연결처리 -> 정보 출력 -> 통신 스레드 생성 ( 통신 소켓 전달 )] 
        private void AcceptThread()
        {
            while (true)
            {
                try
                {
                    //통신 소켓 생성
                    Socket client = server.Accept();

                    IPEndPoint ip = (IPEndPoint)client.RemoteEndPoint;
                    Console.WriteLine("[클라이언트 연결] -- {0} : {1}", ip.Address, ip.Port);

                    sockets.Add(client);

                    Thread thread = new Thread(WorkThread);
                    thread.IsBackground = true;     //******** 백그라운드로 돌려야 스레드의 역할을 한다
                    thread.Start(client);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
        public void WorkThread(object obj)
        {

            Socket client = (Socket)obj;

            //데이터 수신 및 에코( 전송 )
            try
            {
                while (true)
                {

                    //데이터 수신
                    string msg = string.Empty;
                    string msg2 = string.Empty;
                    RecvData(client, out msg);

                    if (RecvDataDel != null)
                        RecvDataDel(client, msg);

                    //데이터 송신(유니캐스트)
                    //SendData(client, msg);

                    //데이터 송신(브로드캐스트)
                    //foreach (Socket clients in sockets)
                    //{
                    //    if (clients == client)
                    //        SendData(clients, msg);
                    //    else
                    //    {
                    //        //msg2 = msg + ip.Address;
                    //        SendData(clients, msg2);
                    //        msg2 = msg;
                    //    }

                    //}
                    Console.WriteLine("\t [송신] : {0}", msg);

                }
            }
            catch (Exception)
            {
                sockets.Remove(client);

                IPEndPoint ip = (IPEndPoint)client.RemoteEndPoint;

                Console.WriteLine("[클라이언트 종료] -- {0} : {1}", ip.Address, ip.Port);

                client.Close();
                client.Dispose();

            }
        }

        #endregion

        #region 가변데이터 처리를 위한 송수신
        public void SendData(Socket sock, string msg)
        {
            byte[] data = Encoding.Default.GetBytes(msg);
            SendData(sock, data);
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
                throw ex;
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

                if(recv_data == 0) throw new Exception("상대방이 연결을 종료하였습니다.");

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
