using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace LoginServer;

public static class Config
{
	public static string ListenIPAddress = "127.0.0.1";
	public static int ListenPort = 7171;

	public static IPAddress? ServerIPAddress;
	public static int ServerPort;
	public static string WorldName = "Avesta";

	public static string DatabaseHost = "127.0.0.1";
	public static string DatabaseUser = "root";
	public static string DatabasePassword = "root";
	public static string DatabaseName = "Avesta";

	public static int AttemptsToLock = 5;
	public static int AttemptsToBan = 30;
	public static int LockDuration = 3600;
	public static int BanDuration = 18000;
	public static int AttemptThreshold = 5;

	public static bool Load(string fileName)
	{
		try
		{
			XmlDocument xmlDoc = new XmlDocument();
			xmlDoc.Load(fileName);

			XmlNode? listenerNode = xmlDoc!.SelectSingleNode("/config/listener");
			if (listenerNode != null)
			{
				ListenIPAddress = listenerNode.Attributes["ip"].Value;
				ListenPort = int.Parse(listenerNode.Attributes["port"].Value);
			}

			XmlNode? serverNode = xmlDoc.SelectSingleNode("/config/server");
			if (serverNode != null)
			{
				ServerIPAddress = IPAddress.Parse(serverNode.Attributes["ip"].Value);
				ServerPort = int.Parse(serverNode.Attributes["port"].Value);
				WorldName = serverNode.Attributes["world"].Value;
			}

			XmlNode? databaseNode = xmlDoc.SelectSingleNode("/config/database");
			if (databaseNode != null)
			{
				DatabaseHost = databaseNode.Attributes["ip"].Value;
				DatabaseUser = databaseNode.Attributes["user"].Value;
				DatabasePassword = databaseNode.Attributes["pass"].Value;
				DatabaseName = databaseNode.Attributes["db"].Value;
			}

			XmlNode? securityNode = xmlDoc.SelectSingleNode("/config/security");
			if (securityNode != null) {
				AttemptsToLock = int.Parse(securityNode.Attributes["attemptsToLock"].Value);
				AttemptsToBan = int.Parse(securityNode.Attributes["attemptsToBan"].Value);
				LockDuration = int.Parse(securityNode.Attributes["lockDuration"].Value);
				BanDuration = int.Parse(securityNode.Attributes["banDuration"].Value);
				AttemptThreshold = int.Parse(securityNode.Attributes["attemptThreshold"].Value);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("Error loading configuration file: " + ex.Message);
			return false;
		}

		return true;
	}
}
