using System.Runtime.CompilerServices;

public static class Log
{
    public static int Line([CallerLineNumber] int line = 0) => line;

    public static string File([CallerFilePath] string path = "") => path;

    public static string Member([CallerMemberName] string name = "") => name;

    public static string Expr(int value, [CallerArgumentExpression("value")] string text = "") => text;
}
