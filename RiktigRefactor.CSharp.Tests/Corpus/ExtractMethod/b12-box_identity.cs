// ATTACK sel Extracted
using System;
class P { static void Main() { object a = 1; object b = a; int raw = 5; /*[sel*/object c = raw; object d = c; b = a; IComparable e = raw;/*]sel*/ Console.WriteLine(ReferenceEquals(a, b) + " " + ReferenceEquals(c, d) + " " + ReferenceEquals(c, e)); } }
