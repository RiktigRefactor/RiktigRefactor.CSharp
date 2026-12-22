// ATTACK a Twice
// ATTACK b n
// ATTACK c Half
// ATTACK d Zero2
// ATTACK e Length
// ATTACK f ToString
static class E { extension(int /*@b*/i) { public int /*@a*/Double() => i * 2; public int /*@c*/Halved => i / 2; public static int /*@d*/Zero => 0; public int /*@e*/Len => 1; public string /*@f*/Str() => "ext"; } }
class P { static void Main() { System.Console.WriteLine(5.Double() + E.Double(i: 3) + 8.Halved + E.get_Halved(8) + int.Zero + E.get_Zero() + "abc".Length + 4.Len); System.Console.WriteLine(5.Str() + 5.ToString()); } }
