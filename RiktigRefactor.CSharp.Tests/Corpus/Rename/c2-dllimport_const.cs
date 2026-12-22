// ATTACK a len
using System.Runtime.InteropServices;
unsafe class P { const string Lib = "libc"; [DllImport(Lib, CharSet = CharSet.Ansi, ExactSpelling = false)] static extern nint /*@a*/strlen(byte* s); static void Main() { byte* s = stackalloc byte[] { 65, 66, 0 }; System.Console.WriteLine(strlen(s)); } }
