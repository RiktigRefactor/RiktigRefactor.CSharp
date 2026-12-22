// ATTACK a len
using System.Runtime.InteropServices;
unsafe class P { [DllImport("libc")] static extern nint /*@a*/strl\u0065n(byte* s); static void Main() { byte* s = stackalloc byte[] { 65, 66, 0 }; System.Console.WriteLine(strlen(s)); } }
