// ATTACK a zz
using System;
using System.Runtime.InteropServices;
partial class P { [DllImport("libc")] internal static extern partial int abs(int s); internal static partial int /*@a*/abs(int s); static void Main() { Console.WriteLine(abs(-3)); } }
