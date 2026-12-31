using System;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;

class Order
{
    public int /*|*/Total => 3;
}

class Program
{
    static void Main()
    {
        var binder = Binder.GetMember(CSharpBinderFlags.None, "Total", typeof(Program), new[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) });
        var site = CallSite<Func<CallSite, object, object>>.Create(binder);
        if (!3.Equals(site.Target(site, new Order())))
        {
            throw new Exception("The binder finds the property by its name when the program runs.");
        }
    }
}
