// ATTACK a Q
using System;
using System.Diagnostics.CodeAnalysis;
class P
{
    [return: NotNullIfNotNull("s")] [method: Obsolete] public static string? /*@a*/F([AllowNull] string s) => s;
    static void Main() { Console.WriteLine(F("x")!.Length); }
}
class Q { }
