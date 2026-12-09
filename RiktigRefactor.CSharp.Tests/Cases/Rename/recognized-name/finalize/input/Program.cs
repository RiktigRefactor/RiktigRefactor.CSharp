using System;
using System.Runtime.CompilerServices;

class Resource
{
    protected void /*|*/Clean() => Program.Log += "cleaned ";

    public void Use() => Clean();
}

class File : Resource
{
    ~File() => Program.Log += "finalized ";
}

class Program
{
    public static string Log = "";

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Allocate() => new File();

    static void Main()
    {
        Allocate();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        Console.WriteLine(Log);
        if (Log != "finalized ")
            throw new Exception("Log was: " + Log);
    }
}
