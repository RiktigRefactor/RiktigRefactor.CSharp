// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
using System;
static class P { extension(int i) { public int /*@a*/Tw => 2 * i; public static int /*@b*/Zr() => 0; public int /*@c*/M() => i + H(); } public static int /*@d*/H() => 5; public static int /*@e*/Old(this int i) => i.Tw + int.Zr(); static void Main() => Console.WriteLine(1.Tw + int.Zr() + 3.M() + 4.Old()); }
static class Q { extension(string s) { public int Tw => 9; } }
