using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UDP_Chat.Models;

namespace UDP_Chat.Services
{
    public class ServerService
    {
        private Socket _socket { get; set; }

        private string _localIPAddress;

        public ServerService()
        {
            _socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            _localIPAddress = GetLocalIPAddress();
            _socket.Bind(new IPEndPoint(IPAddress.Parse(_localIPAddress), 8888));
        }

        public async Task<Message> RecieveMessageAsync()
        {
            var buffer = new byte[1024];

            var receivedData = (await _socket.ReceiveFromAsync(buffer, new IPEndPoint(IPAddress.None, 0)));

            var bytesRead = receivedData.ReceivedBytes;
            var authorIPAddress = (receivedData.RemoteEndPoint as IPEndPoint)?.Address?.ToString();

            var recievedMessage = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            var message = new Message();
            message.Text = recievedMessage;
            message.Time = DateTime.Now.ToShortTimeString();
            if (authorIPAddress == _localIPAddress)
            {
                message.Author = "Me";
            }
            else
            {
                message.Author = authorIPAddress;
            }

            return message;
        }

        private string GetLocalIPAddress()
        {
            string ipAddress = null;

            var networkInterfaces = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 && n.OperationalStatus == OperationalStatus.Up);

            foreach (var networkInterface in networkInterfaces)
            {
                var ipProperties = networkInterface.GetIPProperties();
                var unicastAddresses = ipProperties.UnicastAddresses.Where(a => a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);

                foreach (var unicastAddress in unicastAddresses)
                {
                    if (unicastAddress.Address.ToString() != "127.0.0.1")
                    {
                        ipAddress = unicastAddress.Address.ToString();
                        break;
                    }
                }

                if (!string.IsNullOrEmpty(ipAddress))
                    break;
            }

            return ipAddress;
        }
    }
}
