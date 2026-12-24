// ATTACK a -
// ATTACK b -
using System;
var v = args.Length + 1;
/*@a*/if (v == 1) { Console.WriteLine("one"); Set(); }
if (v == 2) { Console.WriteLine("two"); }
/*@b*/if (v == 3) { Console.WriteLine("three"); H.Go(); }
if (v == 4) { Console.WriteLine("four"); }
void Set() { v = 2; }
static class H { public static void Go() { } }
