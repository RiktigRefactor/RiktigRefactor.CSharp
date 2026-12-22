// ATTACK a Make
// ATTACK b Finish
// ATTACK c Create
// ATTACK d Tsk
using System; using System.Runtime.CompilerServices; using System.Threading.Tasks;
[AsyncMethodBuilder(typeof(B))] class MyTask { public TaskAwaiter GetAwaiter() => Task.CompletedTask.GetAwaiter(); }
class B { MyTask t = new(); public static B /*@a*/Create() { Console.WriteLine("Create"); return new B(); } public static B /*@c*/Other() => new B(); public MyTask /*@d*/Task => t; public void /*@b*/SetResult() { Console.WriteLine("SetResult"); } public void SetException(Exception e) { } public void Start<T>(ref T sm) where T : IAsyncStateMachine => sm.MoveNext(); public void SetStateMachine(IAsyncStateMachine s) { } public void AwaitOnCompleted<TA, TS>(ref TA a, ref TS s) where TA : INotifyCompletion where TS : IAsyncStateMachine { } public void AwaitUnsafeOnCompleted<TA, TS>(ref TA a, ref TS s) where TA : ICriticalNotifyCompletion where TS : IAsyncStateMachine { } }
class P { static async MyTask F() { Console.WriteLine("F"); } static async System.Threading.Tasks.Task Main() { await F(); B.Other(); } }
