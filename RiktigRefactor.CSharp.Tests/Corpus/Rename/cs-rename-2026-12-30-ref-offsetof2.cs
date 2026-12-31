// ATTACK a T1
using System;
using System.Runtime.InteropServices;
struct C { public int Q; public int /*@a*/Total; } class P { static void Main() { Console.WriteLine(Marshal.OffsetOf(typeof(C), "Total")); } }
