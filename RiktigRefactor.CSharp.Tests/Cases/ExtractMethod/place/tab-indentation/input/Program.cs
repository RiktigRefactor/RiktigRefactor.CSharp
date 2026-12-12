class Program
{
	static void Main()
	{
		var total = 1;
		for (var index = 0; index < 3; index++)
		{
			/*[*/if (index > 0)
			{
				total *= 2;
			}/*]*/
		}

		if (total != 4)
		{
			throw new System.Exception("The total should be 4.");
		}
	}
}
