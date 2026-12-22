// ATTACK a A
// ATTACK b Size
class P { static void Main() { var x = new { A = 1 }; var y = new { /*@a*/B = 1 }; object ox = x, oy = y; System.Console.WriteLine(ox.Equals(oy)); System.Console.WriteLine(ox.GetType() == oy.GetType()); System.Console.WriteLine(y.B);
  var z = new { /*@b*/Count = 2 }; System.Console.WriteLine(z); } }
