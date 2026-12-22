// ATTACK a len
using System.Runtime.InteropServices;
unsafe class P { static void Main() { byte* s = stackalloc byte[] { 65, 66, 0 }; System.Console.WriteLine(strlen(s)); [DllImport("libc")] static extern nint /*@a*/strlen(byte* s); } }
