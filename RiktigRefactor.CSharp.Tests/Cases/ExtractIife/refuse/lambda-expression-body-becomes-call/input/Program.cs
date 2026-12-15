using System;

class Receiver
{
    public string Run(Action action) => "instance";
}

static class Extensions
{
    public static string Run(this Receiver receiver, Func<int> function) => "extension";
}

static class Settings
{
    public static int Size => 3;
}

class Program
{
    static void Main()
    {
        var chosen = new Receiver().Run(() => /*[*/Settings.Size * 2/*]*/);
        if (chosen != "extension")
        {
            throw new Exception($"Only a delegate that returns a value fits `Settings.Size * 2`, but the {chosen} method was chosen.");
        }
    }
}
