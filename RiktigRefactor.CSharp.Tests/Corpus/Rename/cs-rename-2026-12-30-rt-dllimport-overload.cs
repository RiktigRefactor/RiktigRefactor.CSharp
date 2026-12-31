// ATTACK a zz
using System;
using System.Runtime.InteropServices;
class P { [DllImport("libc")] static extern int /*@a*/abs(int s); static int abs(string s) => 4; static void Main() { Console.WriteLine(abs(-3) + abs("")); } }
