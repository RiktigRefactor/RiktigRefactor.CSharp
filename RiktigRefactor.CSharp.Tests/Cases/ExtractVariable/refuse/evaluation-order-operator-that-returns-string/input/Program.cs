using System;

class Log
{
    static int calls;

    public static string operator +(Log log, string text) => text + ++calls;

    public static string Next() => "next" + ++calls;
}

class Program
{
    static string Join(string first, string second) => first + "," + second;

    static void Main()
    {
        var log = new Log();
        var text = Join(log + "added", /*[*/Log.Next()/*]*/);
        if (text != "added1,next2")
        {
            throw new Exception("Got " + text);
        }
    }
}
