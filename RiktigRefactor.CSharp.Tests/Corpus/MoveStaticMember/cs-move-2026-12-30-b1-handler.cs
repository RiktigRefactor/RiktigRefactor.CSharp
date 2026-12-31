// ATTACK a Q
using System;
using System.Runtime.CompilerServices;
using System.Text;
[InterpolatedStringHandler]
ref struct H { StringBuilder b; public H(int l, int f, out bool ok) { b = new(); ok = P.On; P.On = !P.On; } public void AppendLiteral(string s) => b.Append(s); public void AppendFormatted<T>(T t) => b.Append(t).Append(typeof(T).Name); public override string ToString() => b?.ToString() ?? "null"; }
class P
{
    public static bool On = true;
    public static string /*@a*/Log(H h) => h.ToString();
    static int N() { Console.WriteLine("N"); return 1; }
    static void Main() { Console.WriteLine(Log($"a{N()}")); Console.WriteLine(Log($"a{N()}")); }
}
class Q { public static string Log(string s) => "str" + s; }
