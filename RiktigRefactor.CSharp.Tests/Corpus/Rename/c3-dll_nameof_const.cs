// ATTACK a clib
// ATTACK b len
using System.Runtime.InteropServices;
class /*@a*/libc { }
unsafe class P { const string Lib = nameof(libc); const string Ep = $"{nameof(strlen)}"; [DllImport(Lib, EntryPoint = Ep)] static extern nint /*@b*/strlen(byte* s);
  static void Main() { byte* s = stackalloc byte[] { 65, 66, 0 }; System.Console.WriteLine(strlen(s)); } }
