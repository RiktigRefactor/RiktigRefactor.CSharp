// ATTACK a V
using System;
interface I { int V => 1; } record R(int /*@a*/W) : I; class P { static void Main() { Console.WriteLine(((I)new R(5)).V); } }
