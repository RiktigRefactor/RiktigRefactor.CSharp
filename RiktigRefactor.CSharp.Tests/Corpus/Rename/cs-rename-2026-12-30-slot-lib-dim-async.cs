// ATTACK a DisposeAsync
// ATTACK b Dispose
using System;
using System.Threading.Tasks;
class A : IDisposable { void IDisposable.Dispose() => Console.WriteLine("e"); public void /*@b*/D() => Console.WriteLine("d"); public ValueTask /*@a*/DA() => default; }
class P { static void Main() { using (new A()) { } } }
