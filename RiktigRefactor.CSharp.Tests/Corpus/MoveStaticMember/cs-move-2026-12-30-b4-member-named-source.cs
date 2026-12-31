// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System;
class P
{
    internal static int H() => 1; internal static int Z = 5; internal class N { public static int I = 6; } internal const string S = "s";
    public static string /*@a*/F(int d = Two) => $"{H()}{Z:d2}{N.I}{S}{d}{new N()}";
    public static int /*@b*/G { get { Z++; return Z; } set { Z = value; N.I = value; } }
    public const string /*@c*/K = S + nameof(H) + nameof(P) + $"{S}";
    internal const int Two = 2;
    static void Main() { Console.WriteLine(F()); G = 3; Console.WriteLine(G + K); Q.Foo(); }
}
class Q { static string P = "x"; class N { public static int I = 66; } static int H() => 11; static int Z => 55; const string S = "bad"; const int Two = 22; public static void Foo() => Console.WriteLine(P.Length + H() + Z + N.I + S + Two); }
