using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Runtime.CompilerServices;
using System.Windows.Threading;


namespace ChatClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string username;
        private TcpClient client;
        private NetworkStream stream;
        private Queue<string> messages;

        public MainWindow()
        {
            InitializeComponent();
            messages = new Queue<string>();
            List<string> list = new List<string>();
            list.Add("Michael");
            // Add more names here or add another page to set username
            Random rnd = new Random();
            username = list[rnd.Next(0, list.Count)];
            IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 14828);
            client = new TcpClient();
            client.Connect(serverEndPoint);
            stream = client.GetStream();
            Thread listenThread = new Thread(Recv);
            listenThread.IsBackground = true;
            listenThread.Start();
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(0.1); 
            timer.Tick += Timer_Tick;
            timer.Start();
            messsage.PreviewKeyDown += EnterPressed;
        }

        private void EnterPressed(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendPressed(sender, e);
            }
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            Update();
        }
        public void Update()
        {
            while (messages.Count > 0)
            {
                chat.Children.Add(new Label { Content = messages.First() });
                messages.Dequeue();
            }
        }

        public void Recv()
        {
            byte[] data = new byte[1024];
            int bytesRead = stream.Read(data, 0, data.Length);
            string message = Encoding.ASCII.GetString(data, 0, bytesRead).Substring(3);
            messages.Enqueue(message);
            string msg = $"CH&{username}";
            data = Encoding.ASCII.GetBytes(msg);
            stream.Write(data, 0, data.Length);
            while (true)
            {
                data = new byte[1024];
                bytesRead = stream.Read(data, 0, data.Length);
                message = Encoding.ASCII.GetString(data, 0, bytesRead).Substring(3);
                messages.Enqueue(message);
            }
        }
        private void SendPressed(object sender, RoutedEventArgs e)
        {
            string msg = $"CH&{messsage.Text.ToString()}";
            byte[] data = Encoding.ASCII.GetBytes(msg);
            stream.Write(data, 0, data.Length);
            messsage.Text = "";
        }
    }
}
