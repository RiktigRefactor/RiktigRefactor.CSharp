// ATTACK a op_Implicit
// ATTACK b op_Addition
// ATTACK c get_Item
// ATTACK d Invoke
class C { public static int /*@a*/ToInt(C c) => 42; public static C /*@b*/Plus(C a, C b) => a; public int /*@c*/At(int i) => i; public int /*@d*/Call(int i) => i; }
class P { static void T(System.Func<object> f) { try { System.Console.WriteLine(f()); } catch (System.Exception e) { System.Console.WriteLine(e.GetType().Name); } }
  static void Main() { dynamic d = new C(); T(() => (int)d); T(() => d + d); T(() => d[1]); T(() => d(1)); } }
