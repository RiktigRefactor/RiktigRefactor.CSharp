// ATTACK a Q
using System;
using System.Runtime.InteropServices;
class P { [DllImport("libc", EntryPoint = "abs", CharSet = CharSet.Ansi)] static extern int /*@a*/abs(int s); static void Main() { Console.WriteLine(abs(-3)); } }
