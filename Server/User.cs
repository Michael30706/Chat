using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    public class User
    {
        private string username;
        private NetworkStream stream;
        public string Username { get { return username; } set { username = value; } }
        public NetworkStream Stream { get { return stream; } set { stream = value; }  }
    }
}
