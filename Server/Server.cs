using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    public class Server
    {
        Socket serverSocket;
        List<ClientHandler> handlers;
        public Server()
        {
            serverSocket= new Socket(AddressFamily.InterNetwork,SocketType.Stream, ProtocolType.Tcp);
            handlers = new List<ClientHandler>();
        }
        
        public void Listen()
        {
            if (serverSocket == null)
            {
                serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            }
            try
            {
                serverSocket.Bind(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 9999));
                serverSocket.Listen();
                MessageBox.Show("Server je pokrenut!");
            }
            catch (SocketException ex)
            {

                Debug.WriteLine($"***SocketException*** {ex.Message}");
            }
        }

        public void Start()
        {
            try
            {
                while (true)
                {
                    Socket klijent = serverSocket.Accept();
                    ClientHandler handler = new ClientHandler(klijent, handlers);
                    handlers.Add(handler);
                    Thread nit = new Thread(handler.HandleRequest);
                    nit.IsBackground = true;
                    nit.Start();
                }
            }
            catch (Exception ex)
            {

                Debug.WriteLine($"***Exception*** ServerStart() error: {ex.Message}");
            }
        }


        public void Stop()
        {
            try
            {
                foreach (ClientHandler handler in handlers)
                {
                    handler.Stop();
                }
                serverSocket?.Close();
                serverSocket = null;
                MessageBox.Show("Server je zaustavljen!");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"***Exception*** ServerStop() error: {ex.Message}");
            }
        }
    }
}
