// ATTACK a item
using System;
class P { static int item = 3; static void Main() { Array.ForEach(new[] { 1, 2 }, /*@a*/i => Console.WriteLine(i + item)); } }
