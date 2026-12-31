// ATTACK a N.Q
// ATTACK b N.Q
using System;
using System.Threading.Tasks;
class C { public int n; }
class En { public int n; public int Current => n; public ValueTask<bool> MoveNextAsync() => new(++n < 3); }
static class B { public static En /*@a*/GetAsyncEnumerator(this C c) => new En();
 public static async Task<int> /*@b*/Sum(C c) { var t = 0; await foreach (var x in c) t += x; return t; } }
class P
{
    static void Main() { Console.WriteLine(B.Sum(new C()).Result); }
}
namespace N { static class Q { public static En GetAsyncEnumerator(this object c) => new En { n = 1 }; } }
