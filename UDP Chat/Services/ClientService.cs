using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace UDP_Chat.Services
{
    public class ClientService
    {
        private Socket _socket { get; set; }
        private IPEndPoint _broadcastAddress;

        public ClientService(string ipAddress = "192.168.0.255",  int port = 8888)
        {
            _socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            _broadcastAddress = new IPEndPoint(IPAddress.Parse(ipAddress), port);
        }

        public async Task SendMessageAsync(string message)
        {
            var bytes = Encoding.UTF8.GetBytes(message);
            await _socket.SendToAsync(bytes, _broadcastAddress);
        }
    }
}
