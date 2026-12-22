// ATTACK a Create
// ATTACK b SetResult
// ATTACK c Start
// ATTACK d Task
// ATTACK e SetException
// ATTACK f AwaitOnCompleted
// ATTACK g Make
// ATTACK h Done
// ATTACK i MyBuilder2
// ATTACK j MyTask2
// ATTACK k AwaitUnsafeOnCompleted
// ATTACK l SetStateMachine
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
[AsyncMethodBuilder(typeof(/*@i*/MyBuilder))]
class /*@j*/MyTask { public int R; public TaskAwaiter<int> GetAwaiter() => Task.FromResult(R).GetAwaiter(); }
class MyBuilder
{
    MyTask t = new MyTask();
    public static MyBuilder /*@g*/Create() => new MyBuilder();
    public static MyBuilder /*@a*/Create2(int x = 0) { Console.WriteLine("Create2"); return new MyBuilder(); }
    public void Start<T>(ref T sm) where T : IAsyncStateMachine => sm.MoveNext();
    public void /*@c*/Start2<T>(ref T sm, int x = 0) where T : IAsyncStateMachine => sm.MoveNext();
    public void SetStateMachine(IAsyncStateMachine sm) { }
    public void /*@l*/Ssm(IAsyncStateMachine sm, int x = 0) { }
    public void /*@h*/SetResult() => t.R = 5;
    public void /*@b*/SetResult2(int r = 0) => t.R = -1;
    public void SetException(Exception e) { }
    public void /*@e*/SetEx2(object e) { }
    public void AwaitOnCompleted<TA, TS>(ref TA a, ref TS s) where TA : INotifyCompletion where TS : IAsyncStateMachine { }
    public void AwaitUnsafeOnCompleted<TA, TS>(ref TA a, ref TS s) where TA : ICriticalNotifyCompletion where TS : IAsyncStateMachine { }
    public void /*@f*/Aoc2<TA, TS>(ref TA a, ref TS s, int x = 0) where TA : INotifyCompletion where TS : IAsyncStateMachine { }
    public void /*@k*/Auoc2<TA, TS>(ref TA a, ref TS s, int x = 0) where TA : ICriticalNotifyCompletion where TS : IAsyncStateMachine { }
    public MyTask Task => t;
    public MyTask /*@d*/Task2 => new MyTask { R = -7 };
}
class P
{
    static async MyTask F() { await System.Threading.Tasks.Task.CompletedTask; }
    static void Main() { Console.WriteLine(F().R); }
}
