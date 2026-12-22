// ATTACK a Count
// ATTACK b Size
// ATTACK c Count
using System.Collections.Generic;
class Bag { public int /*@b*/Count => 1; public int /*@c*/Number => 3; }
static class E { extension(Bag b) { public int /*@a*/Total => 100; public int Size => 200; } extension<T>(List<T> l) { public int Number => -1; } }
class P { static void Main() { var b = new Bag(); System.Console.WriteLine(b.Count + b.Total + b.Size + b.Number + new List<int>().Number); } }
