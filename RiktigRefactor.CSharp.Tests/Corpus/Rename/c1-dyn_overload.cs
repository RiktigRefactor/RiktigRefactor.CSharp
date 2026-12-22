// ATTACK a M
// ATTACK b Inst
class C { public static string M(object o) => "object"; public static string /*@a*/N(int i) => "int"; public string Inst(object o) => "iobj"; public string /*@b*/Other(int i) => "iint"; }
class P { static void Main() { dynamic d = 5; System.Console.WriteLine(C.M(d)); System.Console.WriteLine(new C().Inst(d)); System.Console.WriteLine(C.N(1) + new C().Other(1)); } }
