// ATTACK a Pulled
// ATTACK b Pulled
using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading.Tasks;
[AsyncMethodBuilder(typeof(B))] class My { public Task T; }
class B { public static int Awaits; TaskCompletionSource s = new(); public static B Create() => new B(); public My Task => new My { T = s.Task }; public void SetResult() => s.SetResult(); public void SetException(Exception e) => s.SetException(e); public void SetStateMachine(IAsyncStateMachine m) { } public void Start<T>(ref T m) where T : IAsyncStateMachine => m.MoveNext();
 public void AwaitOnCompleted<A, M>(ref A a, ref M m) where A : INotifyCompletion where M : IAsyncStateMachine { Awaits++; var c = m; a.OnCompleted(() => c.MoveNext()); }
 public void AwaitUnsafeOnCompleted<A, M>(ref A a, ref M m) where A : ICriticalNotifyCompletion where M : IAsyncStateMachine { Awaits++; IAsyncStateMachine c = m; a.OnCompleted(() => c.MoveNext()); } }
class P { static async My F() { int x = 1; /*[a*/await Task.Delay(5); await Task.Delay(5); x++;/*]a*/ Console.WriteLine(x); }
 [AsyncMethodBuilder(typeof(B2))] static async ValueTask G() { int x = 1; /*[b*/await Task.Delay(5); await Task.Delay(5); x++;/*]b*/ Console.WriteLine(x); }
 static async Task Main() { await F().T; Console.WriteLine(B.Awaits); await G(); Console.WriteLine(B2.Awaits); } }
struct B2 { public static int Awaits; AsyncValueTaskMethodBuilder b; public static B2 Create() => new B2 { b = AsyncValueTaskMethodBuilder.Create() }; public ValueTask Task => b.Task; public void SetResult() => b.SetResult(); public void SetException(Exception e) => b.SetException(e); public void SetStateMachine(IAsyncStateMachine m) { } public void Start<T>(ref T m) where T : IAsyncStateMachine => b.Start(ref m);
 public void AwaitOnCompleted<A, M>(ref A a, ref M m) where A : INotifyCompletion where M : IAsyncStateMachine { Awaits++; b.AwaitOnCompleted(ref a, ref m); }
 public void AwaitUnsafeOnCompleted<A, M>(ref A a, ref M m) where A : ICriticalNotifyCompletion where M : IAsyncStateMachine { Awaits++; b.AwaitUnsafeOnCompleted(ref a, ref m); } }
