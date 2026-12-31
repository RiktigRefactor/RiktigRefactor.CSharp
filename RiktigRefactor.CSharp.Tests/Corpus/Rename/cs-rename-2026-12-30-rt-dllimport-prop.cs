// ATTACK a Pid
using System;
using System.Runtime.InteropServices;
class P { static extern int /*@a*/X { [DllImport("libc", EntryPoint = "getpid")] get; } static void Main() { Console.WriteLine(X > 0); } }
