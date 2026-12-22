// ATTACK a clib
// ATTACK b len
using System.Runtime.InteropServices;
class /*@a*/libc { }
unsafe class P { [DllImport(nameof(libc), EntryPoint = nameof(strlen))] static extern nint /*@b*/strlen(byte* s);
  static void Main() { byte* s = stackalloc byte[] { 65, 66, 0 }; System.Console.WriteLine(strlen(s)); } }
