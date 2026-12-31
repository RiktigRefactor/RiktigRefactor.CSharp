// ATTACK a GetAwaiter2
// ATTACK b IsDone
// ATTACK c Res
// ATTACK e OnC
using System;
using System.Threading.Tasks;
class A : System.Runtime.CompilerServices.INotifyCompletion { public bool /*@b*/IsCompleted => true; public int /*@c*/GetResult() => 4; public void /*@e*/OnCompleted(Action a) => a(); }
class C { public A /*@a*/GetAwaiter() => new A(); }
class P { static void Main() => M().GetAwaiter().GetResult(); static async Task M() { dynamic d = new C(); Console.WriteLine(await d); } }
