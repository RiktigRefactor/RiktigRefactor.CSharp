// ATTACK a Q
// ATTACK b Q
using System;
static class P { public static int /*@a*/M(int i) => 1; public static int /*@b*/get_Tw(long i) => 1; static void Main() => Console.WriteLine(M(1) + get_Tw(2) + Q.M("s") + Q.get_Tw(3) + 3.Tw + "s".M()); }
static class Q { extension(string s) { public int M() => 100; } extension(int i) { public int Tw => 1000; } }
