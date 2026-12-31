// ATTACK a d
using System;
class P { static void Main() { dynamic /*@a*/x = 5; Func<int> f = () => x + 1; Console.WriteLine(f()); } }
