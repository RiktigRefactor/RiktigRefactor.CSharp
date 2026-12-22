// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
using System.Runtime.CompilerServices;
int a = 1; int b = 2;
/*[a*/a++; b += a;/*]a*/
Console.WriteLine(a + b);
var c = /*[b*/a * b + args.Length/*]b*/;
Console.WriteLine(c);
/*[c*/Console.WriteLine(Loc());/*]c*/
int Loc() => 5;
static int SLoc(int v) => v * 2;
var d = /*[d*/SLoc(a)/*]d*/;
/*[e*/int e = SLoc(d);/*]e*/
Console.WriteLine(e);
/*[f*/Console.WriteLine(Who());/*]f*/
/*[g*/if (a > 100) return;/*]g*/
static string Who([CallerMemberName] string? m = null) => m!;
/*[h*/Console.WriteLine("end");
T.Go();/*]h*/
static class T { public static void Go() { int q = 3; Console.WriteLine(/*[i*/q + 1/*]i*/); } }
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
