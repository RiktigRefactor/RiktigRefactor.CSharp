// ATTACK a Program
// ATTACK b Q
using System;
Console.WriteLine("top"); G.F(); F();
void F() => Console.WriteLine("local");
Program.K();
class G { public static void /*@a*/F() { Console.WriteLine("G"); } }
partial class Program { public static void /*@b*/K() { Console.WriteLine("K"); } }
class Q { }
