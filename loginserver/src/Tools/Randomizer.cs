using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginServer.Tools;

public static class Randomizer
{
	private static readonly Random random = new();

	public static int Next(int min, int max)
	{
		return random.Next(min, max);
	}
}
