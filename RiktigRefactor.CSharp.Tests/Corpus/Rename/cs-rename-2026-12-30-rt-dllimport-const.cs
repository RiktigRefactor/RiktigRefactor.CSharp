// ATTACK a Len
using System;
using System.Runtime.InteropServices;
class P { [DllImport("libc", EntryPoint = N)] static extern nint F(byte[] s); const string /*@a*/N = "strlen"; static void Main() { Console.WriteLine(F(new byte[] { 1, 2, 0 })); } }
