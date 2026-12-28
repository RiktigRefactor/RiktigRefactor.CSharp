using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

[AsyncMethodBuilder(typeof(Builder))]
class Promise
{
    public int Result;
}

class Builder
{
    readonly Promise promise = new();

    public Promise Task => promise;

    readonly int result;

    Builder(int result) => this.result = result;

    public static Builder Create()
    {
        return new Builder(/*[*/7/*]*/);
    }

    public void Start<TStateMachine>(ref TStateMachine stateMachine)
        where TStateMachine : IAsyncStateMachine
        => stateMachine.MoveNext();

    public void SetStateMachine(IAsyncStateMachine stateMachine)
    {
    }

    public void SetResult() => promise.Result = result;

    public void SetException(Exception exception) => throw exception;

    public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
        where TAwaiter : INotifyCompletion
        where TStateMachine : IAsyncStateMachine
        => awaiter.OnCompleted(stateMachine.MoveNext);

    public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
        where TAwaiter : ICriticalNotifyCompletion
        where TStateMachine : IAsyncStateMachine
        => awaiter.UnsafeOnCompleted(stateMachine.MoveNext);
}

class Program
{
    static async Promise Run() => await Task.CompletedTask;

    static void Main() => Check(Run().Result, 7);

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
