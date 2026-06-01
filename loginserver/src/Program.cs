using LoginServer;
using LoginServer.Network;

Console.WriteLine("TVP .NET LoginServer 0.1 Beta");
Console.WriteLine();

Console.WriteLine("Loading config...");
if (!Config.Load("config.xml"))
{
	Console.WriteLine("Press any key to exit...");
	Console.ReadKey();
	return;
}

Console.WriteLine("Connecting to database...");
if (!Database.Connect())
{
	Console.WriteLine("Press any key to exit...");
	Console.ReadKey();
	return;
}

Server.Start();

Console.ReadKey();
