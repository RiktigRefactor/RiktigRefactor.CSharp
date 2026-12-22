// ATTACK 1 T2
// ATTACK 2 T2
// ATTACK 3 T2
// ATTACK 1_2 T
// ATTACK 4 T2
//// FILE A.cs
using System;
using System.Reflection;
using System.Runtime.CompilerServices;
[AttributeUsage(AttributeTargets.All)] class WhereAttribute : Attribute { public string File, Member; public WhereAttribute([CallerFilePath] string f = "", [CallerMemberName] string m = "") { File = System.IO.Path.GetFileName(f); Member = m; } }
static class S {
    [Where] public static void /*@1_2*//*@1*/Mm() { }
    [Where] public static int /*@2*/Fld;
    public static void /*@3*/Par([Where] int x) { }
    public static int /*@4*/Lam() { var f = [Where] () => 1; return f(); }
}
static class T { }
static class Program { static void Main() {
    Console.WriteLine(((Action)S.Mm).Method.GetCustomAttribute<WhereAttribute>()!.File);
    Console.WriteLine(((Action<int>)S.Par).Method.GetParameters()[0].GetCustomAttribute<WhereAttribute>()!.File);
    Console.WriteLine(S.Fld + S.Lam()); } }
//// FILE B.cs
static class T2 { }
