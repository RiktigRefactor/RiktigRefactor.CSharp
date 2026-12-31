// ATTACK a from
// ATTACK b by
// ATTACK c where
// ATTACK d equals
// ATTACK e select
using System;
using System.Linq;
class P { static void Main() { int /*@a*/a = 1, /*@b*/b = 2, /*@c*/c = 3, /*@d*/d = 4, /*@e*/e = 5; Console.WriteLine(a + b + c + d + e); var q = from x in new[] { 1, 2, 3 } where x < c orderby x descending join y in new[] { 1, 2 } on x equals y + a - 1 group x + b by x % d + e into g select g.Sum() + d; Console.WriteLine(string.Join(",", q)); } }
