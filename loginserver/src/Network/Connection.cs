using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace LoginServer.Network;

public enum ConnectionStatus
{
    Disconnected,
    Connected,
}

public class Connection
{
    public Socket? Socket { get; set; }
    public ConnectionStatus Status { get; set; }
    public Message IncomingMessage { get; set; } = new();
    public Message OutputMessage { get; set; } = new();
	public uint[] SymmetricKey { get; set; } = new uint[4];
    public List<string> Players { get; set; } = [];

	public void Connect(Socket socket)
    {
        Status = ConnectionStatus.Connected;
        Socket = socket;

        BeginReceive();
    }

    public void Disconnect()
    {
        Status = ConnectionStatus.Disconnected;

        try
        {
            Socket!.Close();
        }
        catch (Exception exception)
        {
            Console.WriteLine($"WARNING - Connection.Disconnect: {exception.Message}");
        }
    }

	public string GetIpAddress()
	{
		if (Socket?.RemoteEndPoint is IPEndPoint remoteEndPoint)
		{
			return remoteEndPoint.Address.ToString();
		}
		return string.Empty;
	}

	public Message BeginSend()
    {
        OutputMessage.Position = Message.StartPosition;
        OutputMessage.Length = 0;
		return OutputMessage;
	}

    public void Send()
    {
        OutputMessage.Data[2] = (byte)OutputMessage.Length;
		OutputMessage.Data[3] = (byte)(OutputMessage.Length >> 8);

		OutputMessage.Length += 2;

        OutputMessage.XTEAEncrypt(SymmetricKey);

		OutputMessage.Data[0] = (byte)OutputMessage.Length;
		OutputMessage.Data[1] = (byte)(OutputMessage.Length >> 8);
		OutputMessage.Length += 2;

		try
		{
            Socket!.BeginSend(OutputMessage.Data, 0, OutputMessage.Length, SocketFlags.None, SendCallback, null);
		}
		catch (Exception exception)
		{
			Console.WriteLine($"WARNING - Connection.Send: {exception.Message}");
		}
	}

	private void SendCallback(IAsyncResult ar)
	{
        try
        {
            Socket!.EndSend(ar);
        }
		catch (Exception exception)
		{
			Console.WriteLine($"WARNING - Connection.SendCallback: {exception.Message}");
		}

        Disconnect();
	}

	private void BeginReceive()
    {
        try
        {
            Socket!.BeginReceive(IncomingMessage.Data, 0, 2, SocketFlags.None, HeaderCallback, null);
        }
        catch (Exception exception)
        {
            Console.WriteLine($"WARNING - Connection.BeginReceive: {exception.Message}");
        }
    }

    private void HeaderCallback(IAsyncResult ar)
    {
        try
        {
            var bytesRead = Socket!.EndReceive(ar);

            if (bytesRead == 0)
            {
                Disconnect();
                return;
            }

            IncomingMessage.Length = BitConverter.ToUInt16(IncomingMessage.Data, 0);
            IncomingMessage.Position = 0;

			Socket!.BeginReceive(IncomingMessage.Data, 0, IncomingMessage.Length, SocketFlags.None, EndReceive, null);
		}
        catch (Exception exception)
        {
            Console.WriteLine($"WARNING - Connection.ReceiveCallback: {exception.Message}");
        }
    }

    private void EndReceive(IAsyncResult ar)
    {
        try
        {
            var bytesRead = Socket!.EndReceive(ar);

            if (bytesRead == 0 || bytesRead != IncomingMessage.Length)
            {
                Disconnect();
                return;
            }

            Protocol.ParseMessage(this);
		}
		catch (Exception)
		{
			// Console.WriteLine($"WARNING - Connection.EndReceive: {exception.Message}");
		}
	}
}

