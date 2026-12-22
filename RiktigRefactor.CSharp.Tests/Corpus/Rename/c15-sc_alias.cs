// ATTACK a Console
// ATTACK b L
// ATTACK c Text
// ATTACK d SB
using System; using /*@a*/Log = MyNs.Logger; using L = System.Collections.Generic.List<int>; using /*@b*/M = System.Collections.Generic.List<string>; using SB = System.Text.StringBuilder;
namespace MyNs { static class Logger { public static void WriteLine(string s) => System.Console.Out.WriteLine("log:" + s); } class /*@d*/Buf { public override string ToString() => "buf"; } namespace /*@c*/Sub { class X { public static string Id() => new SB("sb").ToString() + new Buf(); } } }
class P { static void Main() { Log.WriteLine("a"); Console.WriteLine(new L { 1 }.Count + new M().Count + MyNs.Sub.X.Id() + new System.Text.StringBuilder("t")); } }
//// FILE G.cs
global using GA = MyNs.Logger;
class Z { static void F() => GA.WriteLine("z"); }

