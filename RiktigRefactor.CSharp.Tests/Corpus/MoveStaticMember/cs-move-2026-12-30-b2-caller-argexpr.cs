// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
using System; using System.Collections; using System.Runtime.CompilerServices;
class TagAttribute : Attribute { public string N; public TagAttribute(int x, [CallerArgumentExpression("x")] string f = "") { N = f; } }
static class X { public static string Ex(this int x, [CallerArgumentExpression("x")] string f = "") => f; }
class C : IEnumerable { public string S = ""; public void Add(int i, [CallerArgumentExpression("i")] string f = "") => S += f; public IEnumerator GetEnumerator() => null!; }
class I { public string this[int i, [CallerArgumentExpression("i")] string p = ""] => p; }
class B { public string S; public B(int i, [CallerArgumentExpression("i")] string p = "") { S = p; } }
class P : B
{
    P() : base(E()) { }
    public const int /*@a*/K = 1;
    public static int /*@b*/G => 1;
    public static int /*@c*/H => 1;
    public static int /*@d*/J => 1;
    public static int /*@e*/E() => 1;
    [Tag(K)] static void Main() { Console.WriteLine(((TagAttribute)((Action)Main).Method.GetCustomAttributes(typeof(TagAttribute), false)[0]).N); Console.WriteLine(G.Ex() + new C { H }.S + new I()[J] + new P().S); }
}
class Q { }
