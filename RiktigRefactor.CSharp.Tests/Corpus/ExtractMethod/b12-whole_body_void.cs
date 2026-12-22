// ATTACK sel Extracted
using System;
class P { static int s; static void M(int a) { /*[sel*/s += a; Console.WriteLine(s);/*]sel*/ } static void Main() { M(1); M(2); } }
