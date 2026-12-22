// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 Program
// ATTACK 4 T
//// FILE Program.cs
using System;
var T = "local T";
Console.WriteLine(S.Mm() + Helper() + T + Program.Pm() + S.ToProg() + S.Fld);
string Helper() => S.Mm2();
string ToProg() => "local ToProg";
Console.WriteLine(ToProg());
static class S { public static string /*@1*/Mm() => "Mm"; public static string Mm2() => "Mm2"; public static string /*@3*/ToProg() => "S.ToProg"; public static int /*@4*/Fld = 3; }
static class T { }
partial class Program { public static string /*@2*/Pm() => "pm"; }
