// ATTACK a WriteLine
// ATTACK b Abs
using static System.Math; using static Util;
static class Util { public static void /*@a*/Log(string s) => System.Console.Out.WriteLine("log:" + s); public static int /*@b*/Mag(int x) => -5; }
class P { static void Main() { Log("x"); System.Console.WriteLine(Abs(-3) + Mag(1)); } }
