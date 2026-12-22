// ATTACK a M
// ATTACK b M
interface I<T> { string M(T x); }
class C<T> : I<int> { public string /*@a*/N(T x) => "T"; public string M(int x) => "int"; }
class C2<T> : I<int> { public string M(int x) => "int"; public string /*@b*/N(T x) => "T"; }
class P { static void Main() { I<int> i = new C<int>(); System.Console.WriteLine(i.M(1)); I<int> j = new C2<int>(); System.Console.WriteLine(j.M(1)); System.Console.WriteLine(new C<string>().N("s") + new C2<string>().N("s")); } }
