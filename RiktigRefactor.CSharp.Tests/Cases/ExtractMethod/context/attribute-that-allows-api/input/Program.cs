using System.Runtime.Versioning;

class Program
{
    [SupportedOSPlatform("windows")]
    static int Twice(int value)
    {
        return /*[*/value * 2/*]*/;
    }

    static void Main()
    {
    }
}
