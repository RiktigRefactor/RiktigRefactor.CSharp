// ATTACK a z
// ATTACK b w
class Q { public int /*@b*/b = 2; }
class P { static void Main() { int /*@a*/a = 1; var q = new Q(); var t = (a, q.b); System.Console.WriteLine(t.a + t.b); } }
