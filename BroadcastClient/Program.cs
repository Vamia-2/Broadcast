using System.Net.Sockets;
using System.Net;
using System.Net.WebSockets;

Console.WriteLine("Client");

var port = 5000;

var udpClient = new UdpClient(port);

var endpoint = new IPEndPoint(IPAddress.Any, port);

while (true)
{
    byte[] receivedBytes = udpClient.Receive(ref endpoint);

    var message = System.Text.Encoding.UTF8.GetString(receivedBytes);

    Console.WriteLine($"Rceived: {message}");
}
/**
 * На сервері додати можливість вводити повідомлення з консолі
 * 
 * 
 * Створити новий проект - клієнт - на Windows Forms
 * Вікно з повідомленням та дата час отримання.
 * Кнопка "ок" для очищення повідомлення
 * 
 * Якщо прийшло нове повідомлення - заміняємо повідомлення на нове
 * 
 * 
 * 
 * Зробити сервер теж на Windows Forms
 * Поле для вводу повідомлення
 * Кнопка "Відправити"
 * 
 * 
 */