// ATTACK a Q
using System; using System.Threading.Tasks; using System.Runtime.CompilerServices;
[AsyncMethodBuilder(typeof(B))] class T1 { public int R; }
class B { public T1 Task { get; } = new(); public static B /*@a*/Create() => new(); public void SetResult() => Console.WriteLine("res"); public void SetException(Exception e) { } public void SetStateMachine(IAsyncStateMachine m) { } public void Start<S>(ref S s) where S : IAsyncStateMachine => s.MoveNext(); public void AwaitOnCompleted<A, S>(ref A a, ref S s) where A : INotifyCompletion where S : IAsyncStateMachine { } public void AwaitUnsafeOnCompleted<A, S>(ref A a, ref S s) where A : ICriticalNotifyCompletion where S : IAsyncStateMachine { } }
class M { static async T1 F() { } static void Main() { F(); B.Create(); } }
class Q { }
