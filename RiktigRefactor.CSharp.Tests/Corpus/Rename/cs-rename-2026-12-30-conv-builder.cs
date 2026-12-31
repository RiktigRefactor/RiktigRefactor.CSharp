// ATTACK a SetResult2
// ATTACK b MM
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
[AsyncMethodBuilder(typeof(MB))] class MT { public string S = ""; } class /*@b*/MB { public MT Task { get; } = new(); public static MB Create() => new(); public void Start<T>(ref T s) where T : IAsyncStateMachine => s.MoveNext(); public void SetStateMachine(IAsyncStateMachine s) { } public void /*@a*/SetResult() => Task.S = "done"; public void SetException(Exception e) { } public void AwaitOnCompleted<A, S>(ref A a, ref S s) where A : INotifyCompletion where S : IAsyncStateMachine { } public void AwaitUnsafeOnCompleted<A, S>(ref A a, ref S s) where A : ICriticalNotifyCompletion where S : IAsyncStateMachine { } }
class P { static async MT F() { await System.Threading.Tasks.Task.CompletedTask; } static void Main() { Console.WriteLine(F().S); } }
