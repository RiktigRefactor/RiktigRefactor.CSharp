// ATTACK a GetAwaiter
using System;
using System.Threading.Tasks;
class C : Awaitable { public A /*@a*/G() => new A(2); } class Awaitable { public A GetAwaiter() => new A(1); }
class A(int r) : System.Runtime.CompilerServices.INotifyCompletion { public bool IsCompleted => true; public int GetResult() => r; public void OnCompleted(Action a) => a(); }
class P { static void Main() => M().GetAwaiter().GetResult(); static async Task M() { dynamic d = new C(); Console.WriteLine(await d); } }
