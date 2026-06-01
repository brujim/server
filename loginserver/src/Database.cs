using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using MySqlConnector;
using LoginServer.Network;

namespace LoginServer;

public enum ResultType
{
	Success,
	Error,
	PasswordIncorrect,
}

public static class Database
{
	private static MySqlConnection? Connection { get; set; }

	public static bool Connect()
	{
		try
		{
			Connection = new MySqlConnection($"Server={Config.DatabaseHost};Database={Config.DatabaseName};Uid={Config.DatabaseUser};Pwd={Config.DatabasePassword};");
			Connection.Open();
		}
		catch (Exception exception)
		{
			Console.WriteLine($"ERROR - Database.Connect: {exception.Message}");
			return false;
		}

		return true;
	}

	public static ResultType AuthenticateAccount(int accountNumber, ReadOnlySpan<char> password)
	{
		try
		{
			using var command = new MySqlCommand("SELECT password FROM accounts WHERE id = @accountNumber", Connection!);
			command.Parameters.AddWithValue("@accountNumber", accountNumber);

			using var reader = command.ExecuteReader();
			if (!reader.Read())
				return ResultType.Error;

			var storedPassword = reader.GetString(0);

			var sourceBytes = Encoding.UTF8.GetBytes(password.ToString());
			var hashBytes = SHA1.HashData(sourceBytes);
			var hash = BitConverter.ToString(hashBytes).Replace("-", String.Empty);

			if (!storedPassword.Equals(hash, StringComparison.OrdinalIgnoreCase))
			{
				return ResultType.PasswordIncorrect;
			}
		}
		catch (Exception exception)
		{
			Console.WriteLine($"ERROR - Database.AuthenticateAccount: {exception.Message}");
			return ResultType.Error;
		}

		return ResultType.Success;
	}

	public static DateTime GetPremiumEnd(int accountNumber)
	{
		try
		{
			using var command = new MySqlCommand("SELECT premium_ends_at FROM accounts WHERE id = @accountNumber", Connection!);
			command.Parameters.AddWithValue("@accountNumber", accountNumber);

			using var reader = command.ExecuteReader();
			if (!reader.Read())
				return DateTime.MinValue;

			var time = DateTimeOffset.FromUnixTimeSeconds(reader.GetInt32(0)).DateTime;
			if (time < DateTime.Now)
				return DateTime.MinValue;

			return time;
		}
		catch (Exception exception)
		{
			Console.WriteLine($"ERROR - Database.GetPremiumEnd: {exception.Message}");
		}

		return DateTime.MinValue;
	}

	public static void GetPlayers(Connection connection, int accountNumber)
	{
		connection.Players.Clear();

		try
		{
			using var command = new MySqlCommand("SELECT name FROM players WHERE account_id = @accountNumber", Connection!);
			command.Parameters.AddWithValue("@accountNumber", accountNumber);

			using var reader = command.ExecuteReader();
			while (reader.Read())
			{
				connection.Players.Add(reader.GetString(0));
			}
		}
		catch (Exception exception)
		{
			Console.WriteLine($"ERROR - Database.GetPlayers: {exception.Message}");
		}
	}
}
