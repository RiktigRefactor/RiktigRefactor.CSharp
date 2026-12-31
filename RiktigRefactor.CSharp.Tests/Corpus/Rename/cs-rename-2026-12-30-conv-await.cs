// ATTACK a GetAwaiter
// ATTACK b UnsafeOnCompleted
// ATTACK c GetAwaiter
using System;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
class A : Task { public A() : base(() => { }) { } public TaskAwaiter<int> /*@a*/G() => Task.FromResult(4).GetAwaiter(); } static class X { public static TaskAwaiter /*@c*/H(this TimeSpan t) => Task.CompletedTask.GetAwaiter(); }
struct W : ICriticalNotifyCompletion { public bool IsCompleted => false; public void GetResult() { } public void OnCompleted(Action a) { Console.WriteLine("on"); a(); } public void /*@b*/U(Action a) { Console.WriteLine("un"); a(); } void ICriticalNotifyCompletion.UnsafeOnCompleted(Action a) { Console.WriteLine("eun"); a(); } } class V { public W GetAwaiter() => default; }
class P { static async Task M() { await new V(); var a = new A(); a.RunSynchronously(); await a; } static void Main() => M().Wait(); }
