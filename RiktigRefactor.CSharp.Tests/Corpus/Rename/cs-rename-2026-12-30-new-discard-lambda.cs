// ATTACK a _
// ATTACK b _
using System;
class P { static int Main2(Func<int, int, int> f) => f(1, 2); static void Main() { Console.WriteLine(Main2((_, /*@a*/b) => b)); Console.WriteLine(Main2((/*@b*/a, _) => a)); Console.WriteLine(Main2((_, _) => 3)); } }
