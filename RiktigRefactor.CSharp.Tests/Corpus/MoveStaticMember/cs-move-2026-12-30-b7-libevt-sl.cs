// ATTACK a Q
using System; using System.Collections.Generic; using System.Linq; using System.Threading; using System.Threading.Tasks;
class R { public static Func<int>? Fd, Fd2; public static event Func<int>? Ev; public static void Fire() => S(Ev!); public static T Id<T>(T t) => t; static List<object> L = new();
  public static void S(object o) { foreach (var x in L) Console.Write((ReferenceEquals(x, o) ? "S" : "-") + (x is Delegate a && o is Delegate b && ReferenceEquals(a.Target, b.Target) ? "T" : "-") + (x.Equals(o) ? "E" : "-") + " "); L.Add(o); Console.WriteLine(o.GetType().Name); } }
class StackT { } record Rc(Func<int> F); class Ex(Func<int> f) : Exception { public Func<int> F = f; }
class M { static void Main() { P.F(); P.F(); P.G(); Q.G(); } }
class P { internal static int H() => 3; public static void /*@a*/F() { AppDomain.CurrentDomain.ProcessExit += (s, e) => { }; R.S(1); var x = new Progress<int>(i => { }); x.ProgressChanged += (s, e) => { }; } public static void G() { Func<int> f = static () => 2; R.S(f); } }
class Q { public static void G() { Func<int> f = static () => 2; R.S(f); } }
