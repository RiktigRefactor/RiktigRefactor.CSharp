using System;

class Program
{
    static int Next() => throw new InvalidOperationException();

    static int Run()
    {
        var /*|*/number = Next();
        try
        {
            return number;
        }
        catch (InvalidOperationException)
        {
            return 0;
        }
    }

    static void Main()
    {
        var caught = "";
        try
        {
            Run();
        }
        catch (InvalidOperationException)
        {
            caught += "outside";
        }

        if (caught != "outside")
        {
            throw new Exception("Expected the exception to leave Run, but it was caught " + caught + ".");
        }
    }
}
