// ATTACK a T
// ATTACK b T
using System; using System.Runtime.InteropServices;
[BestFitMapping(false, ThrowOnUnmappableChar = true)]
class S { public static int /*@a*/Len(string s) { return strlen(s); [DllImport("libc")] static extern int strlen(string s); } public static int /*@b*/Other() => 3; }
class T { }
class P { static void Main() { Console.WriteLine(S.Len("abc") + S.Other()); } }
