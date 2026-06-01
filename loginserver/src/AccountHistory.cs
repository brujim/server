using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginServer;

public class AccountEntry
{
	public int LockCount;
	public int FailedAttempts;
	public DateTime LastAuthentication;
	public DateTime LockedUntil;
}

public static class AccountHistory
{
	private static readonly Dictionary<int, AccountEntry> _accountHistory = [];

	public static AccountEntry GetAccountEntry(int accountNumber)
	{
		if (!_accountHistory.ContainsKey(accountNumber))
			_accountHistory[accountNumber] = new AccountEntry();

		return _accountHistory[accountNumber];
	}

	public static void AddSuccessfulLogin(int accountNumber)
	{
		var accountEntry = GetAccountEntry(accountNumber);
		accountEntry.LastAuthentication = DateTime.Now;
	}

	public static void AddFailedLoginAttempt(int accountNumber)
	{
		var accountEntry = GetAccountEntry(accountNumber);
		accountEntry.FailedAttempts++;

		if (accountEntry.FailedAttempts >= Config.AttemptsToLock)
		{
			accountEntry.LockCount++;
			accountEntry.FailedAttempts = 0;
			accountEntry.LockedUntil = DateTime.Now.AddMinutes(Config.LockDuration);

			Console.WriteLine($"Account {accountNumber} has been locked for {Config.LockDuration} minutes until {accountEntry.LockedUntil}.");
		}
	}
}
