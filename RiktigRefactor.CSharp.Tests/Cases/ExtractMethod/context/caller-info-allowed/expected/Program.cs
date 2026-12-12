using System.Runtime.CompilerServices;

public static class Log
{
    public static int Line([CallerLineNumber] int line = 0) => line;

    public static string File([CallerFilePath] string path = "") => path;

    public static string Member([CallerMemberName] string name = "") => name;
}

class Order
{
    public void Run()
    {
        (string? member, int line, string? file) = Extracted();
        if (member.Length == 0 || line <= 0 || file != "Program.cs")
        {
            throw new System.Exception($"Got {member}, {line}, {file}.");
        }
    }

    private static (string?, int, string?) Extracted()
    {
        var member = Log.Member();
        var line = Log.Line();
        var file = Log.File();
        return (member, line, file);
    }
}

class Program
{
    static void Main() => new Order().Run();
}
