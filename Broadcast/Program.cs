using System.Net.Sockets;

Console.WriteLine("Server");

var udpClient = new UdpClient
{
    EnableBroadcast = true
};

var broadcastAddress = System.Net.IPAddress.Broadcast;

var port = 5000;

var enpdoint = new System.Net.IPEndPoint(broadcastAddress, port);

while (true)
{

    //var message = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
    var message = Console.ReadLine();
    var data = System.Text.Encoding.UTF8.GetBytes(message);

    await udpClient.SendAsync(data, data.Length, enpdoint);
    Console.WriteLine($"Sent: {message}");
    await Task.Delay(5000);
}
