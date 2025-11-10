using System.Net.Sockets;
using System.Text;

class RelayClient
{
    static async Task Main()
    {
        Console.WriteLine("=== P2P Relay Client ===");
        Console.Write("Your nickname: ");
        var name = Console.ReadLine() ?? "Anonymous";

        Console.Write("Server IP: ");
        var ip = Console.ReadLine() ?? "127.0.0.1";

        var client = new TcpClient();
        await client.ConnectAsync(ip, 9000);
        var stream = client.GetStream();

        // gửi nickname trước
        var nameBytes = Encoding.UTF8.GetBytes(name);
        await stream.WriteAsync(nameBytes);

        Console.WriteLine($"✅ Connected to relay {ip}:9000");

        //khởi chạy 1 task nền song song để lắng nghe tin nhắn liên tục
        _ = Task.Run(() => ListenLoop(stream));

        while (true)
        {
            var text = Console.ReadLine();
            if (text == null) continue;
            if (text.ToLower() == "exit") break;
            var data = Encoding.UTF8.GetBytes(text);
            await stream.WriteAsync(data);
        }
    }

    static async Task ListenLoop(NetworkStream stream)
    {
        var buf = new byte[4096];
        while (true)
        {
            try
            {
                int len = await stream.ReadAsync(buf);
                if (len == 0) break;
                Console.WriteLine(Encoding.UTF8.GetString(buf, 0, len));
            }
            catch { break; }
        }
    }
}