// ATTACK a abs
using System;
using System.Runtime.InteropServices;
class P { [DllImport("libc", EntryPoint = "abs")] static extern int /*@a*/F(int s); static void Main() { Console.WriteLine(F(-3)); } }
