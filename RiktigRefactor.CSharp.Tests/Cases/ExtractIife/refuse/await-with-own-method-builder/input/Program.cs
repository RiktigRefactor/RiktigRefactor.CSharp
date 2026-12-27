using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

struct CountingBuilder
{
    AsyncValueTaskMethodBuilder builder;

    public static int Awaits { get; private set; }

    public ValueTask Task => builder.Task;

    public static CountingBuilder Create() => new() { builder = AsyncValueTaskMethodBuilder.Create() };

    public void Start<TStateMachine>(ref TStateMachine machine)
        where TStateMachine : IAsyncStateMachine
        => builder.Start(ref machine);

    public void SetStateMachine(IAsyncStateMachine machine) => builder.SetStateMachine(machine);

    public void SetResult() => builder.SetResult();

    public void SetException(Exception exception) => builder.SetException(exception);

    public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine machine)
        where TAwaiter : INotifyCompletion
        where TStateMachine : IAsyncStateMachine
    {
        Awaits++;
        builder.AwaitOnCompleted(ref awaiter, ref machine);
    }

    public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine machine)
        where TAwaiter : ICriticalNotifyCompletion
        where TStateMachine : IAsyncStateMachine
    {
        Awaits++;
        builder.AwaitUnsafeOnCompleted(ref awaiter, ref machine);
    }
}

class Program
{
    [AsyncMethodBuilder(typeof(CountingBuilder))]
    static async ValueTask WaitTwiceAsync()
    {
        /*[*/await Task.Yield();
        await Task.Yield();/*]*/
        Console.WriteLine("waited");
    }

    static void Main()
    {
        WaitTwiceAsync().AsTask().GetAwaiter().GetResult();
        if (CountingBuilder.Awaits != 2)
        {
            throw new Exception("The builder of the method sees each of its awaits.");
        }
    }
}
