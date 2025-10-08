using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Collections.Generic;
using System.Diagnostics.PerformanceData;
using System.Threading;
namespace Server
{

    public class Program
    {

        public static void Main()
        {
            //StartServer();
            ChatServer server = new ChatServer(); 
            server.Run();
        }
    }
}
