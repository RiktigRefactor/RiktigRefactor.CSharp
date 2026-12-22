// ATTACK a labs
// ATTACK b labs
// ATTACK c labs
// ATTACK d labs
// ATTACK e labs
// ATTACK f labs
// ATTACK g labs
// ATTACK i Nm
// ATTACK k toupper
using System;
using System.Runtime.InteropServices;
using DI = System.Runtime.InteropServices.DllImportAttribute;
static class N1 { [DllImport("libc")] public static extern int /*@a*/abs(int x); }
static class N2 { [DI("libc")] public static extern int /*@b*/abs(int x); }
static class N3 { [method: DllImport("libc")] public static extern int /*@c*/abs(int x); }
static class N4 { [DllImport("libc", EntryPoint = nameof(abs))] public static extern int /*@d*/abs(int x); }
static class N5 { const string E = nameof(abs); [DllImport("libc", EntryPoint = E)] public static extern int /*@e*/abs(int x); }
static class N6 { const string E = $"{nameof(abs)}"; const string F = E; [DllImport("libc", EntryPoint = F)] public static extern int /*@f*/abs(int x); }
static class N7 { public static int /*@g*/abs = 0; [DllImport("libc", EntryPoint = nameof(N7.abs))] public static extern int Abs2(int x); }
static class N9 { public const string /*@i*/Name = "abs"; [DllImport("libc", EntryPoint = Name)] public static extern int Abs3(int x); }
static class N11 { [DllImport("libc", EntryPoint = "tolower")] public static extern int /*@k*/lower(int x); }
class P
{
    static void Main()
    {
        Console.WriteLine(N1.abs(-1) + N2.abs(-2) + N3.abs(-3) + N4.abs(-4) + N5.abs(-5) + N6.abs(-6) + N7.Abs2(-7) + N7.abs + N9.Abs3(-9));
        Console.WriteLine(N11.lower('A'));
    }
}
