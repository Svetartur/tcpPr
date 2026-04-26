using System.Net;
using System.Net.Sockets;
using System.Text;

namespace tcpPr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //TcpListener serve = new TcpListener(1984);
            IPAddress ip = IPAddress.Parse("127.0.0.1");
            int port = 1984;
            TcpListener server = new TcpListener(ip, port);

            server.Start();
            Console.WriteLine($"Server started on {port}");

            TcpClient client = server.AcceptTcpClient();
            Console.WriteLine($"Client connected {client.Client}");

            NetworkStream stream = client.GetStream();

            try
            {
                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);

                string message = System.Text.Encoding.UTF8.GetString(buffer, 0, bytesRead);
                Console.WriteLine($"Received message: {message}");

                string answer = "Echo:" + message;
                stream.Write(Encoding.UTF8.GetBytes(message));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                stream.Close();
                client.Close();
                Console.WriteLine("Disconnected");
            }
        }
    }
}
