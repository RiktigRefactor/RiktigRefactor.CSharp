using System;

class Program
{
    static bool EndsStatement(string line) => Extracted(line) == ';';

    private static char Extracted(string line) => line[^1];

    static void Main()
    {
        if (!EndsStatement("a;") || EndsStatement("a"))
        {
            throw new Exception("The last character is wrong.");
        }
    }
}
