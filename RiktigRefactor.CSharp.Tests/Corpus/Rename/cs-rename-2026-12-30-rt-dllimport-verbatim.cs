// ATTACK a @abs2
using System;
using System.Runtime.InteropServices;
class P { [DllImport("libc")] static extern int /*@a*/@abs(int s); static void Main() { Console.WriteLine(@abs(-3)); } }
