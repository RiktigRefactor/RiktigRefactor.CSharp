// ATTACK a AppendFormatted
// ATTACK b lvl
// ATTACK c AppendLiteral
using System;
using System.Runtime.CompilerServices;
[InterpolatedStringHandler] struct H { public string S; public H(int a, int b, int l) { S = "l" + l; } public void /*@c*/L(string s) { S += s; } public void AppendLiteral(object s) { S += "o" + s; } public void AppendFormatted(object o) { S += "obj"; } public void /*@a*/F(int o) { S += "int"; } }
class P { static void Log(int /*@b*/level, [InterpolatedStringHandlerArgument("level")] H h) => Console.WriteLine(h.S); static void Main() => Log(3, $"a{1}"); }
