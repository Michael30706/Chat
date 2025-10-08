using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Server
{
    public class ChatServer
    {
        private List<User> clients = new List<User>();
        private Queue<string> messages = new Queue<string>();
        private TcpListener listener;
        public bool MessageRelevant(string message)
        { 
            return message.StartsWith("CH&"); 
        }

        public void ClientThread(User user)
        {
            string username = user.Username;
            NetworkStream stream = user.Stream;
            while (true)
            {
                byte[] data;
                int bytesRead;
                try
                {
                    data = new byte[1024];
                    bytesRead = stream.Read(data, 0, data.Length);
                    string message = Encoding.ASCII.GetString(data, 0, bytesRead).Substring(3);
                    messages.Enqueue(username + ": " + message);
                }
                catch
                {
                    user.Stream.Close();
                    lock (clients)
                    {
                        clients.Remove(user);
                    }
                    Console.WriteLine($"{user.Username} has disconnected!");
                    break;
                }
            }
        }
        
        public void AcceptClients()
        {
            while (true)
            {
                try
                {
                    User user = new User();
                    TcpClient tcpClient = listener.AcceptTcpClient();
                    NetworkStream stream = tcpClient.GetStream();
                    string message = $"CH&welcome!";
                    byte[] data = Encoding.ASCII.GetBytes(message);
                    stream.Write(data, 0, data.Length);
                    data = new byte[1024];
                    int bytesRead = stream.Read(data, 0, data.Length);
                    string username = Encoding.ASCII.GetString(data, 0, bytesRead).Substring(3);
                    user.Stream = stream;
                    user.Username = username;
                    Console.WriteLine($"{username} connected.");
                    lock (clients)
                    {
                        clients.Add(user);
                    }

                    Thread clientThread = new Thread(() => { ClientThread(user); });
                    clientThread.IsBackground = true;
                    clientThread.Start();
                    Thread.Sleep(1000);
                }
                catch
                {

                }
                
            }
        }
        public void Run()
        {
            StartServer();
        }

        public void StartServer()
        {
            IPAddress ipAddress = IPAddress.Parse("0.0.0.0"); 
            int port = 55555;

            // Create a TCP/IP socket
            listener = new TcpListener(ipAddress, port);
            listener.Start();
            Thread acceptClients = new Thread(AcceptClients);
            acceptClients.IsBackground = true;
            acceptClients.Start();
            
            while (true)
            {
                try
                {
                    lock (messages)
                    {
                        while (messages.Count > 0)
                        {
                            Console.WriteLine(messages.First());
                            foreach (User client in clients)
                            {
                                byte[] data = Encoding.ASCII.GetBytes($"CH&{messages.First()}");
                                try
                                {
                                    client.Stream.Write(data, 0, data.Length);
                                }
                                catch (Exception ex)
                                {
                                    lock(clients) 
                                    {
                                        Console.WriteLine($"{client.Username} has disconnected!");
                                        client.Stream.Close();
                                        clients.Remove(client);
                                    }
                                    
                                }
                            }
                            messages.Dequeue();
                        }
                    }
                }
                catch (Exception ex) 
                {
                    
                }


                Thread.Sleep(200);
            }
        }
    }
}
