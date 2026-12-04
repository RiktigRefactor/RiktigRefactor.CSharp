using System.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>
/// Captures what a program writes to the console, although tests run in parallel and share one console.
/// Each captured program has its own buffer, which flows to the threads and tasks it starts.
/// </summary>
public class ConsoleCapture : TextWriter
{
    static readonly AsyncLocal<StringBuilder?> Current = new();
    static readonly Lock InstallLock = new();

    readonly TextWriter _original;

    ConsoleCapture(TextWriter original)
    {
        this._original = original;
    }

    static bool IsInstalled { get; set; }

    public override Encoding Encoding => this._original.Encoding;

    public static string Run(Action program)
    {
        InstallOnce();
        var buffer = new StringBuilder();
        Current.Value = buffer;
        try
        {
            program();
        }
        finally
        {
            Current.Value = null;
        }

        lock (buffer)
        {
            return buffer.ToString();
        }
    }

    public override void Write(char value)
    {
        if (Current.Value is not { } buffer)
        {
            this._original.Write(value);
            return;
        }

        lock (buffer)
        {
            buffer.Append(value);
        }
    }

    static void InstallOnce()
    {
        lock (InstallLock)
        {
            if (IsInstalled)
            {
                return;
            }

            Console.SetOut(new ConsoleCapture(Console.Out));
            Console.SetError(new ConsoleCapture(Console.Error));
            IsInstalled = true;
        }
    }
}
