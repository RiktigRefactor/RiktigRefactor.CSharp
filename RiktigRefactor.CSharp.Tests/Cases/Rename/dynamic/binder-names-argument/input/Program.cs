using System;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;

class Calculator
{
    public int Subtract(int /*|*/left, int right) => left - right;
}

class Program
{
    static void Main()
    {
        var binder = Binder.InvokeMember(
            CSharpBinderFlags.None,
            "Subtract",
            null,
            typeof(Program),
            new[]
            {
                CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
                CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.NamedArgument, "right"),
                CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.NamedArgument, "left"),
            });
        var site = CallSite<Func<CallSite, object, int, int, object>>.Create(binder);
        if (!8.Equals(site.Target(site, new Calculator(), 2, 10)))
        {
            throw new Exception("The binder gives the arguments to the parameters by their names.");
        }
    }
}
