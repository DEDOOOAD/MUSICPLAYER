using System;
using Network;

namespace SoundPlayer
{
    internal partial class Manager
    {
        private MyClient client = new MyClient();
        private const string Server_IP = "220.90.180.193";     // 220.90.180.193
        private const int Server_PORT = 8000;

        public bool ServerConnect()
        {
            try
            {
                client.Start(Server_IP, Server_PORT);
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                return false;
            }
        }

        public void Disconnect()
        {
            client.Dispose();
        }
    }
}
