using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoginServer.Security;
using LoginServer;
using System.Net.NetworkInformation;

namespace LoginServer.Network;

public static class Protocol
{
	public static void ParseMessage(Connection connection)
	{
		var currentTime = DateTime.Now;
		var lastAttempt = ClientHistory.GetLastAttempt(connection.GetIpAddress());
		var timeDifference = currentTime - lastAttempt;

		if (timeDifference.TotalMilliseconds < Config.AttemptThreshold)
		{
			connection.Disconnect();
			return;
		}

		ClientHistory.UpdateAttempt(connection.GetIpAddress());

		var message = connection.IncomingMessage;

		var command = message.ReadByte();
		if (command != 0x01)
		{
			connection.Disconnect();
			return;
		}

		var operatingSystem = message.ReadShort();
		var clientVersion = message.ReadShort();

		message.Position += 12;

		if (!message.RSADecrypt())
		{
			connection.Disconnect();
			return;
		}

		connection.SymmetricKey[0] = (uint)message.ReadInt();
		connection.SymmetricKey[1] = (uint)message.ReadInt();
		connection.SymmetricKey[2] = (uint)message.ReadInt();
		connection.SymmetricKey[3] = (uint)message.ReadInt();

		var accountNumber = message.ReadInt();
		var password = message.ReadString();

		if (accountNumber == 0 || string.IsNullOrEmpty(password))
		{
			SendMessage(connection, "You must enter a valid account number and password.");
			return;
		}

		var clientEntry = ClientHistory.GetClientEntry(connection.GetIpAddress());
		if (DateTime.Now < clientEntry.BanishmentUntil)
		{
			SendMessage(connection, "Your IP-Address is blocked.");
			return;
		}

		var accountLoginResult = Database.AuthenticateAccount(accountNumber, password.AsSpan());
		if (accountLoginResult != ResultType.Success)
		{
			SendMessage(connection, "Account number or password is not correct.");
			AccountHistory.AddFailedLoginAttempt(accountNumber);
			ClientHistory.AddFailedLoginAttempt(connection.GetIpAddress());
			return;
		}

		AccountHistory.AddSuccessfulLogin(accountNumber);
		ClientHistory.AddSuccessfulLogin(connection.GetIpAddress());

		SendCharacterList(connection, accountNumber);
	}

	private static void SendMessage(Connection connection, string message)
	{
		var outputMessage = connection.BeginSend();
		if (outputMessage is null)
			return;

		outputMessage.AddByte(0x0A);
		outputMessage.AddString(message);
		connection.Send();
	}

	private static void SendCharacterList(Connection connection, int accountNumber)
	{
		var outputMessage = connection.BeginSend();
		if (outputMessage is null)
			return;

		Database.GetPlayers(connection, accountNumber);

		var players = connection.Players;
		if (players.Count == 0)
		{
			SendMessage(connection, "You have no characters in your account.\nHead to the website and create one now!");
			return;
		}

		outputMessage.AddByte(0x64);
		outputMessage.AddByte(players.Count);

		for (var i = 0; i < players.Count; i++)
		{
			outputMessage.AddString(players[i]);
			outputMessage.AddString(Config.WorldName);
			outputMessage.AddBytes(Config.ServerIPAddress.GetAddressBytes(), 4);
			outputMessage.AddShort(Config.ServerPort);
		}

		var premiumEnd = Database.GetPremiumEnd(accountNumber);
		if (premiumEnd == DateTime.MinValue)
		{
			outputMessage.AddShort(0x00);
		}
		else
		{
			var timeLeft = premiumEnd - DateTime.Now;
			outputMessage.AddShort(timeLeft.Days);
		}

		connection.Send();
	}
}
