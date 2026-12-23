using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

[AsyncMethodBuilder(typeof(WorkBuilder<>))]
class Work<T>(Task<T> task)
{
    public Task<T> Task { get; } = task;
}

class WorkBuilder<T>
{
    readonly TaskCompletionSource<T> source = new();

    public static WorkBuilder<T> Create() => new();

    public Work<T> Task => new(source.Task);

    public void Start<TStateMachine>(ref TStateMachine machine)
        where TStateMachine : IAsyncStateMachine
        => machine.MoveNext();

    public void SetStateMachine(IAsyncStateMachine machine)
    {
    }

    public void SetResult(T result) => source.SetResult(result);

    public void SetException(Exception exception) => source.SetException(exception);

    public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine machine)
        where TAwaiter : INotifyCompletion
        where TStateMachine : IAsyncStateMachine
        => awaiter.OnCompleted(machine.MoveNext);

    public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine machine)
        where TAwaiter : ICriticalNotifyCompletion
        where TStateMachine : IAsyncStateMachine
        => awaiter.UnsafeOnCompleted(machine.MoveNext);
}

class Program
{
    static async Work<int> LoadAsync(int number)
    {
        await Task.Yield();
        /*[*/if (number < 0)
        {
            return 0;
        }

        return number;/*]*/
    }

    static void Main()
    {
        if (LoadAsync(-1).Task.GetAwaiter().GetResult() != 0 || LoadAsync(4).Task.GetAwaiter().GetResult() != 4)
        {
            throw new Exception("The number is wrong.");
        }
    }
}
