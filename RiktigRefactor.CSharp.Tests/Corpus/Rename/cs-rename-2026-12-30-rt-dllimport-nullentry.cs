// ATTACK a Q
using System;
using System.Runtime.InteropServices;
class P { const CharSet EntryPoint = CharSet.Ansi; [DllImport("libc", CharSet = EntryPoint)] static extern int /*@a*/abs(int s); static void Main() { Console.WriteLine(abs(-3)); } }
