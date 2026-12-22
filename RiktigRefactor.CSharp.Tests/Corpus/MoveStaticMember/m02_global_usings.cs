// ATTACK 1 Lib.T
// ATTACK 2 Lib.T
// ATTACK 3 Other.T3
// ATTACK 4 Lib.T
//// FILE G.cs
global using static Lib.S;
global using A = Lib.S;
global using Lib;
//// FILE Lib.cs
namespace Lib {
    public static class S {
        public static string /*@1*/Mm() => "Mm";
        public static string /*@2*/Ext(this string s) => "Ext";
        public static string /*@3*/Ext3(this string s) => "Ext3";
        public const string /*@4*/Kk = "Kk";
    }
    public static class T { }
}
namespace Other { public static class T3 { } }
//// FILE P.cs
using System;
namespace App { static class Program { static void Main() { Console.WriteLine(Mm() + A.Mm() + S.Mm() + "x".Ext() + "y".Ext3() + Kk + A.Kk); } } }
