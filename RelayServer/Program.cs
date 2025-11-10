using System.Net;
using System.Net.Sockets;
using System.Text;

class RelayServer
{
    static List<TcpClient> clients = new();

    static async Task Main()
    {
        Console.Title = "Relay Server";
        var listener = new TcpListener(IPAddress.Any, 9000);
        listener.Start();
        Console.WriteLine("🚀 Relay server started on port 9000...");

        //luôn chờ để có user kết nối đến
        while (true)
        {
            var client = await listener.AcceptTcpClientAsync();
            clients.Add(client);
            Console.WriteLine($"✅ New client connected ({clients.Count} online)");

            _ = Task.Run(() => HandleClient(client));
        }
    }

    static async Task HandleClient(TcpClient client)
    {
        var stream = client.GetStream();
        var buffer = new byte[4096];
        string? name = null;

        try
        {
            // Client sends nickname first
            int nameLen = await stream.ReadAsync(buffer);
            name = Encoding.UTF8.GetString(buffer, 0, nameLen);
            Console.WriteLine($"👤 {name} joined.");

            while (true)
            {
                int len = await stream.ReadAsync(buffer);
                if (len == 0) break;

                var msg = Encoding.UTF8.GetString(buffer, 0, len);
                Console.WriteLine($"[{name}] {msg}");

                // Broadcast to others
                foreach (var c in clients)
                {
                    if (c == client) continue;
                    try
                    {
                        await c.GetStream().WriteAsync(Encoding.UTF8.GetBytes($"{name}: {msg}"));
                    }
                    catch { }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ {name} disconnected: {ex.Message}");
        }
        finally
        {
            clients.Remove(client);
            client.Close();
        }
    }
}
