// ATTACK a labs
// ATTACK b labs
// ATTACK c labs
// ATTACK d Pid
// ATTACK e labs
// ATTACK f labs
// ATTACK g labs
// ATTACK h @abs
// ATTACK i abs
using System;
using System.Runtime.InteropServices;
static class N1 { [DllImport("libc")] public static extern int /*@a*/@abs(int x); }
static class N2 { [DllImport("libc")] public static extern int /*@b*/\u0061bs(int x); }
static class N3 { [DllImport("libc"), System.Diagnostics.DebuggerHidden] /* c */ [Obsolete("x", false)] public static extern int /*@c*/abs(int x); }
static class N4 { public static extern int /*@d*/getpid { [DllImport("libc", EntryPoint = "abs")] get; } public static extern int PP { [DllImport("libc", EntryPoint = "getppid")] get; } }
static class N5 { [DllImport(dllName: "libc", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)] public static extern int /*@e*/abs(int x); }
static class N6 { [DllImportAttribute("libc"
    // comment
    )] public static extern int /*@f*/abs(int x); }
static class N7 { [System.Runtime.InteropServices.DllImport("libc", EntryPoint = "ab" + "s")] public static extern int /*@g*/abs(int x); }
static class N8 { [DllImport("libc")] public static extern int /*@h*/abs(int x); }
static class N9 { [DllImport("libc", EntryPoint = "abs")] public static extern int /*@i*/myabs(int x); }
class P
{
#pragma warning disable CS0618
    static void Main()
    {
        Console.WriteLine(N1.abs(-1) + N2.abs(-2) + N3.abs(-3) + N5.abs(-5) + N6.abs(-6) + N7.abs(-7) + N8.abs(-8) + N9.myabs(-9));
        Console.WriteLine(N4.getpid == N4.getpid);
    }
}
