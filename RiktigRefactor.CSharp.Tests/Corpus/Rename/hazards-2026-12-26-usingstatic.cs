// ATTACK a Sin
// ATTACK b Math
// ATTACK c Console2
using System; using static System.Math; using static Mine;
static class Mine { public static double /*@a*/Wave(double x) => 42; }
static class /*@b*/Calc { public static int Abs(int x) => 7; }
namespace /*@c*/Q { class Z { } }
class P { static void Main() { Console.WriteLine(Sin(0)); Console.WriteLine(Wave(0)); Console.WriteLine(Math.Abs(-1)); Console.WriteLine(Calc.Abs(1)); } }
