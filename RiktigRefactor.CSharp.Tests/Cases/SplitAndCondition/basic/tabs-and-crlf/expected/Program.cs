using System;

class Program
{
	static string Run(int points)
	{
		if (points > 3)
		{
			if (points < 9)
			{
				return "body";
			}
		}

		return "none";
	}

	static void Main()
	{
		if (Run(3) + Run(5) != "nonebody")
		{
			throw new Exception(Run(3) + Run(5));
		}
	}
}
