// ATTACK a Size
// ATTACK b Size
// ATTACK c Size
class Box { public int /*@a*/Count = 3; public int /*@b*/Count2 = 3; public int /*@c*/Count3 = 3; int M() { var a = new { Count, this.Count2, x = 1 }; var b = new { Count3, Size = 5 }; System.Console.WriteLine(a + " " + b); return a.Count; } static void Main() { System.Console.WriteLine(new Box().M()); } }
