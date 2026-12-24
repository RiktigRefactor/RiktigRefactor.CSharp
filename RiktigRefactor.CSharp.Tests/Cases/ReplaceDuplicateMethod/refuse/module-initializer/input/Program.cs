using System.Runtime.CompilerServices;

static class Setup
{
    public static int Runs;

    [ModuleInitializer]
    internal static void /*keep:|*/Start() => Runs++;

    [ModuleInitializer]
    internal static void /*|*/Begin() => Runs++;
}

class Program
{
    static void Main()
    {
        if (Setup.Runs != 2)
        {
            throw new System.Exception("ran " + Setup.Runs);
        }
    }
}
