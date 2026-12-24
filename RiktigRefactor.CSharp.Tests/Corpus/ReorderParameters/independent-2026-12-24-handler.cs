// ATTACK a formattedCount,literalLength
// ATTACK b format,alignment,value
using System;
using System.Runtime.CompilerServices;
[InterpolatedStringHandler]
struct H
{
    public string S;
    public /*@a*/H(int literalLength, int formattedCount) { S = literalLength + "," + formattedCount + ":"; }
    public void AppendLiteral(string s) { S += s; }
    public void /*@b*/AppendFormatted(int value, int alignment = 0, string format = null) { S += value + "|" + alignment + "|" + format; }
}
class P
{
    static string Show(H h) => h.S;
    static void Main()
    {
        Console.WriteLine(Show($"abc{5,3:x}d{6}"));
    }
}
