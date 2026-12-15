using System;

class Receiver
{
    public string Run(Action action) => "instance";
}

static class Extensions
{
    public static string Run(this Receiver receiver, Func<int> function) => "extension";
}

class Program
{
    static void Main()
    {
        var text = "abc";
        var chosen = new Receiver().Run(() => /*[*/text.Length/*]*/);
        if (chosen != "extension")
        {
            throw new Exception($"Only a delegate that returns a value fits `text.Length`, but the {chosen} method was chosen.");
        }
    }
}
