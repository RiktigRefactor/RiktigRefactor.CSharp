using System;
/*|*/using System.Text;

/// <summary>Uses Text.</summary>
class Program
{
    static void Main()
    {
        if (Math.Max(1, 2) != 2)
        {
            throw new Exception("2 is more than 1.");
        }
    }
}
