using System.Collections.Generic;
using System.Runtime.CompilerServices;

static class Log
{
    public static readonly List<string> Lines = new List<string>();

    public static void Write([CallerMemberName] string caller = "") => Lines.Add(caller);
}

static class Work
{
    public static void /*keep:|*/Run() => Log.Write();

    public static void /*|*/Go() => Log.Write();
}

class Program
{
    static void Main()
    {
        Work.Go();
        if (Log.Lines[0] is not ("Go" or "Run"))
        {
            throw new System.Exception("wrong caller");
        }
    }
}
