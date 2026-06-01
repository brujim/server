using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginServer;

public class ClientEntry
{
	public int LockCount;
	public int FailedAttempts;
	public DateTime LastAttempt = DateTime.Now;
	public DateTime LastAuthentication = DateTime.Now;
	public DateTime BanishmentUntil = DateTime.MinValue;
}

public class ClientHistory
{
	private static readonly Dictionary<string, ClientEntry> _clientHistory = [];

	public static ClientEntry GetClientEntry(string ipAddress)
	{
		if (!_clientHistory.ContainsKey(ipAddress))
			_clientHistory[ipAddress] = new ClientEntry();

		return _clientHistory[ipAddress];
	}

	public static DateTime GetLastAttempt(string ipAddress)
	{
		return GetClientEntry(ipAddress).LastAttempt;
	}

	public static void UpdateAttempt(string ipAddress)
	{
		var clientEntry = GetClientEntry(ipAddress);
		clientEntry.LastAttempt = DateTime.Now;
	}

	public static void AddSuccessfulLogin(string ipAddress)
	{
		var clientEntry = GetClientEntry(ipAddress);
		clientEntry.LastAuthentication = DateTime.Now;
	}

	public static void AddFailedLoginAttempt(string ipAddress)
	{
		var clientEntry = GetClientEntry(ipAddress);
		clientEntry.FailedAttempts++;

		if (clientEntry.FailedAttempts >= Config.AttemptsToBan)
		{
			clientEntry.LockCount++;
			clientEntry.FailedAttempts = 0;
			clientEntry.BanishmentUntil = DateTime.Now.AddMinutes(Config.BanDuration);

			Console.WriteLine($"Client {ipAddress} has been banned for {Config.BanDuration} minutes until {clientEntry.BanishmentUntil}.");
		}
	}
}
