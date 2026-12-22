// ATTACK a Size
// ATTACK b n
// ATTACK c q
// ATTACK d Len
// ATTACK e Size
// ATTACK f Wide
using System.Linq;
class Box { public int /*@a*/Count = 3; public static int /*@d*/SCount = 4; public int /*@e*/Num => 9; public Box Self => this; public int /*@f*/W; }
class P { static void Main() { var box = new Box(); Box? nb = box; int /*@b*/local = 1; System.Console.WriteLine(new { box.Count, local, Box.SCount, nb?.Num, box.Self.Self.W });
  var r = from /*@c*/a in new[] { 1, 2 } let b = a * 2 select new { a, b }; foreach (var e in r) System.Console.WriteLine(e); } }
