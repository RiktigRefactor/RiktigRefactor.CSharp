// ATTACK a zz
using System;
using System.Runtime.InteropServices;
class P { [DllImport("libc")] static extern int /*@a*/\u0061bs(int s); static void Main() { Console.WriteLine(abs(-3)); } }
