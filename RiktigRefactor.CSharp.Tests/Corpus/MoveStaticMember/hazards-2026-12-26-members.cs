// ATTACK a T
// ATTACK b T
// ATTACK c T
// ATTACK d T
// ATTACK e T
// ATTACK f T
// ATTACK g T
// ATTACK h T
// ATTACK i T
// ATTACK j T
using System; using System.Collections.Generic; using System.Linq;
class S {
 public static int Count;
 public static int /*@a*/Inc() => ++Count;
 public static IEnumerable<int> /*@b*/Gen() { Count++; yield return Count; yield return Count * 2; }
 public static int /*@c*/Fact(int n) => n < 2 ? 1 : n * Fact(n - 1);
 public static int /*@d*/Prop { get => Count; set => Count = value * 2; }
 public static event Action /*@e*/Ev { add { Count += 5; } remove { Count -= 2; } }
 public const int /*@f*/K = 5;
 [ThreadStatic] public static int /*@g*/TS;
 public static int /*@h*/Def(int x = K, string s = nameof(Count)) => x + s.Length;
 public static Func<int> /*@i*/Clos(int v) => () => v + Count;
 public static string /*@j*/Lock() { lock (typeof(P)) { return typeof(S).Name.Length + ""; } }
}
class T { public static int Fact(long n) => -1; }
class P { static void Main() { Console.WriteLine(S.Inc()); Console.WriteLine(string.Join(",", S.Gen())); Console.WriteLine(S.Fact(5)); S.Prop += 3; Console.WriteLine(S.Prop); Action a = () => { }; S.Ev += a; S.Ev -= a; Console.WriteLine(S.Count + S.K); S.TS++; Console.WriteLine(S.TS); Console.WriteLine(S.Def()); Console.WriteLine(S.Clos(2)()); Console.WriteLine(S.Lock()); Console.WriteLine(T.Fact(3L)); } }
