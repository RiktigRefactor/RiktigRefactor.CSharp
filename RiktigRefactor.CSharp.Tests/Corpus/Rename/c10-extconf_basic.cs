// ATTACK a Show
// ATTACK b Show
// ATTACK c Inc
// ATTACK d Val
class C { public string Show() => "inst"; public int v; }
struct S { public int v; public void Inc() { v += 100; } public int Val => -1; }
static class X { public static string /*@a*/Display(this C c) => "ext"; public static string /*@b*/Disp2<T>(this T c) where T : C => "ext2"; public static void /*@c*/Bump(this ref S s) { s.v++; } public static int /*@d*/Get(this in S s) => s.v; }
class P { static C Make() { System.Console.WriteLine("make"); return new C(); } static void Main() { var c = new C(); C? n = null; System.Console.WriteLine(c.Show() + c.Display() + c.Disp2() + Make().Display() + (n?.Display() ?? "null") + c?.Display());
  System.Func<string> f = c.Display; System.Console.WriteLine(f()); var s = new S(); s.Bump(); s.Bump(); System.Console.WriteLine(s.v + s.Get()); S[] arr = new S[1]; arr[0].Bump(); System.Console.WriteLine(arr[0].v + arr[0].Get()); } }
