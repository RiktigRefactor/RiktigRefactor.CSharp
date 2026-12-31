// ATTACK a DisposeAsync
// ATTACK b GetAsyncEnumerator
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
class E { public int Current => 1; int n; public async Task<bool> MoveNextAsync() { await Task.Yield(); return n++ < 1; } public async Task /*@a*/D() { await Task.Yield(); Console.WriteLine("disp"); } } class A { public E GetAsyncEnumerator() => new(); } class B : A { public E /*@b*/G() { Console.WriteLine("B"); return new(); } }
class P { static async Task M() { await foreach (var x in new B()) Console.WriteLine(x); } static void Main() => M().Wait(); }
