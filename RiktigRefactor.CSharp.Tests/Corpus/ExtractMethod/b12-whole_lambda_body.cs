// ATTACK sel Extracted
using System;
class P { static void Main() { Func<int, int, int> f = (a, b) => { /*[sel*/int c = a + b; c *= 2;/*]sel*/ return c; }; Console.WriteLine(f(1, 2)); } }
