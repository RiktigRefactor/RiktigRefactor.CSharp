// ATTACK a Len
// ATTACK b getpid
using System;
using System.Runtime.InteropServices;
class P { [DllImport("libc")] static extern nint /*@a*/strlen(byte[] s); static int /*@b*/G() => 1; static void Main() { Console.WriteLine(strlen(new byte[] { 1, 2, 0 }) + G()); } }
