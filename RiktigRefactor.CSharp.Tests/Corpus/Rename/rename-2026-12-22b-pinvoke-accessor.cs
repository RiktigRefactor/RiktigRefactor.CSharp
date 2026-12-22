// ATTACK a Pid
// ATTACK b getpid
// ATTACK c get_getppid
using System;
using System.Runtime.InteropServices;
static class N4
{
    public static extern int /*@a*/getpid { [DllImport("libc")] get; }
    public static extern int /*@b*/Ppid { [DllImport("libc", EntryPoint = "getppid")] get; }
    [DllImport("libc", EntryPoint = "getppid")] public static extern int /*@c*/Raw();
}
class P
{
    static void Main()
    {
        try { Console.WriteLine(N4.getpid > 0); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        Console.WriteLine(N4.Ppid == N4.Raw());
    }
}
