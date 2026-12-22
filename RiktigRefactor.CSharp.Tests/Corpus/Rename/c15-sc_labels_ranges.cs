// ATTACK a done
// ATTACK b x
// ATTACK c g
// ATTACK d y
using System; using System.Linq;
class P { static void Main() { int i = 0; /*@a*/again: i++; if (i < 3) goto again; goto done; done: Console.WriteLine(i);
  var q = from /*@b*/a in new[] { 1, 2, 3 } let y = a * 2 join /*@d*/b in new[] { 2, 4 } on y equals b into grp from x in grp group x by a into /*@c*/h select h.Key + h.Sum(); Console.WriteLine(string.Join(",", q)); } }
