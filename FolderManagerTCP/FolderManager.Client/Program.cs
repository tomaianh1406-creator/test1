using System;
using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main()
    {
        TcpClient client = new TcpClient("127.0.0.1", 5000);
        NetworkStream stream = client.GetStream();

        Console.WriteLine("Connected to server!");

        while (true)
        {
            Console.Write("Enter command: ");
            string command = Console.ReadLine();

            byte[] data = Encoding.UTF8.GetBytes(command);
            stream.Write(data, 0, data.Length);

            byte[] buffer = new byte[4096];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);

            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine("Server response:");
            Console.WriteLine(response);
        }
    }
}