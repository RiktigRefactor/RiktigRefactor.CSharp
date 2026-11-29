using System.Runtime.CompilerServices;
public static class Log
{
    public static string Line([CallerLineNumber] int line = 0) => line.ToString();
    public static string File([CallerFilePath] string path = "") => System.IO.Path.GetFileName(path);
    public static string Expr(int value, [CallerArgumentExpression("value")] string text = "") => text;
}
