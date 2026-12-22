// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T2
// ATTACK 4 T2
// ATTACK 5 T
using System;
using System.Runtime.CompilerServices;
static class W { public static string File([CallerFilePath] string f = "") => System.IO.Path.GetFileName(f); public static string Mem([CallerMemberName] string m = "") => m; public static int Line([CallerLineNumber] int l = 0) => l; }
static class S {
#line 10 "virtual_a.cs"
    public static string /*@1*/Where() => W.File();
    public static string /*@2*/Who() => W.Mem();
    public static string /*@3*/Where3() => W.File();
    public static string /*@4*/Who4 => W.Mem();
    public static int /*@5*/Ln() => W.Line();
#line default
}
#line 20 "virtual_b.cs"
static class T { }
#line default
static class Program { static void Main() {
    Console.WriteLine(S.Where()); Console.WriteLine(S.Who()); Console.WriteLine(S.Where3()); Console.WriteLine(S.Who4); Console.WriteLine(S.Ln() > 0); } }
//// FILE Other.cs
static class T2 { }
