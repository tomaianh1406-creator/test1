using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Program
{
    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 5000);
        server.Start();

        Console.WriteLine("Server started at port 5000...");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            Console.WriteLine("Client connected");

            Thread thread = new Thread(() => HandleClient(client));
            thread.Start();
        }
    }

    static void HandleClient(TcpClient client)
    {
        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[4096];

        while (true)
        {
            try
            {
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                if (bytesRead == 0) break;

                string request = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();
                string response = ProcessCommand(request);

                byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                stream.Write(responseBytes, 0, responseBytes.Length);
            }
            catch
            {
                break;
            }
        }

        client.Close();
    }

    static string ProcessCommand(string command)
    {
        try
        {
            string[] parts = command.Split(' ', 2);
            string action = parts[0].ToUpper();
            string path = parts.Length > 1 ? parts[1] : "";

            switch (action)
            {
                case "CREATE":
                    Directory.CreateDirectory(path);
                    return "Folder created successfully";

                case "DELETE":
                    Directory.Delete(path, true);
                    return "Folder deleted successfully";

                case "SORTNAME":
                    return SortByName(path);

                case "SORTSIZE":
                    return SortBySize(path);

                default:
                    return "Invalid command";
            }
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }

    static string SortByName(string path)
    {
        if (!Directory.Exists(path))
            return "Directory not found";

        var dirs = new DirectoryInfo(path)
            .GetDirectories()
            .OrderBy(d => d.Name)
            .Select(d => d.Name);

        return string.Join("\n", dirs);
    }

    static string SortBySize(string path)
    {
        if (!Directory.Exists(path))
            return "Directory not found";

        var dirs = new DirectoryInfo(path)
            .GetDirectories()
            .Select(d => new
            {
                Name = d.Name,
                Size = GetDirectorySize(d)
            })
            .OrderByDescending(d => d.Size)
            .Select(d => $"{d.Name} - {d.Size / 1024} KB");

        return string.Join("\n", dirs);
    }

    static long GetDirectorySize(DirectoryInfo dir)
    {
        return dir.GetFiles("*", SearchOption.AllDirectories)
                  .Sum(file => file.Length);
    }
}