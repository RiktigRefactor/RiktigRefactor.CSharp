// ATTACK a z
static class X { extension((int, int) t) { public string a => "ext-a"; } }
class P { static void Main() { int /*@a*/a = 1, b = 2; var t = (a, b); System.Console.WriteLine(t.a); } }
