using System;
using System.Threading;
using XProtocol;
using XProtocol.Serializator;

namespace TCPClient
{
    internal class Program
    {
        private static int _handshakeMagic;

        private static void Main()
        {
            Console.Title = "XClient";
            Console.ForegroundColor = ConsoleColor.White;
            
            var client = new XClient();
            client.OnPacketRecieve += OnPacketRecieve;
            client.Connect("127.0.0.1", 4910);

            var rand = new Random();
            _handshakeMagic = rand.Next();

            Thread.Sleep(1000);
            
            Console.WriteLine("Sending handshake packet..");

            client.QueuePacketSend(
                XPacketConverter.Serialize(
                    XPacketType.TestMessage,
                    new XPacketCardPlayed
                    {
                        CardId = 15,
                        TargetId = 1
                    })
                    .ToPacket());

            while(true) {}
        }

        private static void OnPacketRecieve(byte[] packet)
        {
            var parsed = XPacket.Parse(packet);

            if (parsed != null)
            {
                ProcessIncomingPacket(parsed);
            }
        }

        private static void ProcessIncomingPacket(XPacket packet)
        {
            var type = XPacketTypeManager.GetTypeFromPacket(packet);

            switch (type)
            {
                case XPacketType.Handshake:
                    ProcessHandshake(packet);
                    break;
                case XPacketType.Unknown:
                    break;
                case XPacketType.TestMessage:
                    ProcessCardPlayed(packet);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private static void ProcessHandshake(XPacket packet)
        {
            var handshake = XPacketConverter.Deserialize<XPacketHandshake>(packet);

            if (_handshakeMagic - handshake.MagicHandshakeNumber == 15)
            {
                Console.WriteLine("Рукопожатие");
            }
        }
        
        private static void ProcessCardPlayed(XPacket packet)
        {
            var cardPlayed = XPacketConverter.Deserialize<XPacketCardPlayed>(packet);

            if (cardPlayed.CardId == 15)
            {
                Console.WriteLine($"Айди карты {cardPlayed.CardId}");
                Console.WriteLine($"Айди цели: {cardPlayed.TargetId}");
                Console.WriteLine("мы правильно пришли");
            }
            else Console.WriteLine("чето не так");
        }
    }
}
