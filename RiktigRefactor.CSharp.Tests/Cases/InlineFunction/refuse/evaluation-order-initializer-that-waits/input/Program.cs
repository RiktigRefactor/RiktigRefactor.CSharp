using System;
using System.Threading.Tasks;

class Session
{
    public static Session? Current;

    public Session()
    {
        Current = this;
    }

    public int UserId { get; init; }

    public void Report(TaskCompletionSource<int> login)
    {
        Program.Show(UserId, Program./*|*/Count(login));
    }
}

static class Program
{
    static string shown = "";

    public static void Show(int userId, int logins) => shown = $"user {userId}, {logins} login";

    public static int Count(TaskCompletionSource<int> source) => Complete(source);

    public static int Complete(TaskCompletionSource<int> login)
    {
        login.SetResult(42);
        return 1;
    }

    static async Task OpenAsync(TaskCompletionSource<int> login)
    {
        _ = new Session { UserId = await login.Task };
    }

    static void Main()
    {
        var login = new TaskCompletionSource<int>();
        var opening = OpenAsync(login);
        Session.Current!.Report(login);
        if (shown != "user 0, 1 login")
        {
            throw new Exception("Got " + shown);
        }
    }
}
