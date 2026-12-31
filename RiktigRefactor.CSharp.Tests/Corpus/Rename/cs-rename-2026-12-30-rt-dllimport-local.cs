// ATTACK a Len
using System;
using System.Runtime.InteropServices;
class P { static void Main() { [DllImport("libc")] static extern nint /*@a*/strlen(byte[] s); Console.WriteLine(strlen(new byte[] { 1, 2, 0 })); } }
