// ATTACK a V
using System;
interface I { int V { get; } } record B(int V) : I; record R(int /*@a*/W) : B(1), I; class P { static void Main() { Console.WriteLine(((I)new R(5)).V); } }
