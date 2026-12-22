// ATTACK a enabled
// ATTACK b flag
class C { public string M(int x, bool /*@a*/flag = false) => "A" + flag; public string M(string s, bool /*@b*/on = true) => "B" + on; }
class P { static void Main() { dynamic d = 5; System.Console.WriteLine(new C().M(d, flag: true)); } }
