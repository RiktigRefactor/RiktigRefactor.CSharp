// ATTACK a Q
using System;
class P { public static int /*@a*/F() => 1; // t static void Main() { Console.WriteLine(F() + Q.G()); } }
class Q { // c public static int G() => 2; // d }
