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
        var /*|*/logins = Program.Complete(login);
        Program.Show(UserId, logins);
    }
}

static class Program
{
    static string shown = "";

    public static void Show(int userId, int logins) => shown = $"user {userId}, {logins} login";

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
        if (shown != "user 42, 1 login")
        {
            throw new Exception("Got " + shown);
        }
    }
}
