// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T
// ATTACK 5 T
// ATTACK 6 T
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
[CollectionBuilder(typeof(S), "Create")] class MyColl : IEnumerable<int> { public int N; public IEnumerator<int> GetEnumerator() { yield return N; } IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
[CollectionBuilder(typeof(S), nameof(S.Create2))] class MyColl2 : IEnumerable<int> { public int N; public IEnumerator<int> GetEnumerator() { yield return N; } IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
class S {
    public static MyColl /*@1*/Create(ReadOnlySpan<int> xs) => new MyColl { N = xs.Length };
    public static MyColl2 /*@2*/Create2(ReadOnlySpan<int> xs) => new MyColl2 { N = xs.Length };
    internal static int /*@3*/Hidden() => 5;
    internal static int /*@4*/HidFld;
    [System.Diagnostics.CodeAnalysis.DynamicDependency("Kept", typeof(S))] public static int /*@5*/Kept() => 1;
}
static class Acc {
    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "Hidden")] public static extern int Call(S? s);
    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "HidFld")] public static extern ref int Fld(S? s);
}
[AsyncMethodBuilder(typeof(MyBuilder))] class MyTask { public int R; public Awaiter GetAwaiter() => new Awaiter { R = R }; public Task GetAwaiter2() => Task.CompletedTask;
    public struct Awaiter : INotifyCompletion { public int R; public bool IsCompleted => true; public int GetResult() => R; public void OnCompleted(Action a) => a(); } }
class MyBuilder {
    MyTask t = new MyTask();
    public static MyBuilder /*@6*/Create() => new MyBuilder();
    public void Start<TSM>(ref TSM sm) where TSM : IAsyncStateMachine => sm.MoveNext();
    public void SetStateMachine(IAsyncStateMachine sm) { }
    public void SetResult() => t.R = 4; public void SetException(Exception e) { }
    public MyTask Task => t;
    public void AwaitOnCompleted<TA, TSM>(ref TA a, ref TSM sm) where TA : INotifyCompletion where TSM : IAsyncStateMachine { }
    public void AwaitUnsafeOnCompleted<TA, TSM>(ref TA a, ref TSM sm) where TA : ICriticalNotifyCompletion where TSM : IAsyncStateMachine { }
}
class T { }
static class Program {
    
    static async MyTask Am2() { await new MyTask().GetAwaiter2(); }
    static void Main() {
    MyColl c = [1, 2, 3]; foreach (var x in c) Console.WriteLine(x);
    MyColl2 c2 = [1, 2]; foreach (var x in c2) Console.WriteLine(x);
    Console.WriteLine(Acc.Call(null)); Acc.Fld(null) = 4; Console.WriteLine(S.HidFld); Console.WriteLine(S.Kept());
    Console.WriteLine(Am2().R); } }
