using System;

class Program
{
    static string Run(Func<int> make) => "int " + make();

    static string Run(Func<double> make) => "double " + make();

    static void Main()
    {
        var chosen = Run(() =>
        {
            return Extracted();
        });
        if (chosen != "int 2")
        {
            throw new Exception($"The overload should take an int, but is {chosen}.");
        }
    }

    private static int Extracted()
    {
        if (Environment.ProcessorCount < 0)
        {
            return 1;
        }

        return 2;
    }
}
