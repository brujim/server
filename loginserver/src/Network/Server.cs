using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace LoginServer.Network;

public static class Server
{
    private static TcpListener? Listener { get; set; }
    private static readonly Connection[] connections = new Connection[1000];

    public static void Start()
    {
        Listener = new TcpListener(IPAddress.Parse(Config.ListenIPAddress), Config.ListenPort);
		Listener.Start();

		Console.WriteLine($"Login-server started on port {Config.ListenPort}.");

        for (var i = 0; i < connections.Length; i++)
            connections[i] = new Connection();

		Listener?.BeginAcceptSocket(AcceptCallback, null);
	}

    private static void AcceptCallback(IAsyncResult ar)
    {
        try
        {
			Listener?.BeginAcceptSocket(AcceptCallback, null);

			var socket = Listener?.EndAcceptSocket(ar);

            if (socket == null)
                return;

			var connection = connections.FirstOrDefault(x => x.Status == ConnectionStatus.Disconnected);
            if (connection is null)
            {
                socket.Close();
                return;
            }

            connection.Connect(socket);
		}
        catch (Exception exception)
        {
            Console.WriteLine($"WARNING - Server.AcceptCallback: {exception.Message}");

            // begin accepting the next connection either ways
			Listener?.BeginAcceptSocket(AcceptCallback, null);
		}
    }
}
