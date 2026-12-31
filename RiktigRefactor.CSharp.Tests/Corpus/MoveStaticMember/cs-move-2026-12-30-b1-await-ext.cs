// ATTACK b N.Q
using System;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
class C { }
static class B { public static TaskAwaiter<int> GetAwaiter(this C c) => Task.FromResult(1).GetAwaiter(); }
class P
{
 public static async Task<int> /*@b*/Sum(C c) => await c;
    static void Main() { Console.WriteLine(Sum(new C()).Result); }
}
namespace N { class Q { } static class R { public static TaskAwaiter<int> GetAwaiter(this C c) => Task.FromResult(2).GetAwaiter(); } }
