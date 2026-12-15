using System;
using System.Collections.Generic;

class Registry
{
    public static readonly bool HandlersCompareEqual;

    static Registry()
    {
        var handlers = new List<Action>();
        for (var i = 0; i < 2; i++)
        {
            ((Action<List<Action>>)(static (handlers) =>
            {
                handlers.Add(() => { });
            }))(handlers);
        }

        Action? subscribed = handlers[0];
        subscribed -= handlers[1];
        HandlersCompareEqual = handlers[0] == handlers[1] && handlers[0].Equals(handlers[1]) && subscribed is null;
    }
}

class Program
{
    static void Main()
    {
        if (!Registry.HandlersCompareEqual)
        {
            throw new Exception("Delegates made from the same lambda should be equal, so one unsubscribes the other.");
        }
    }
}
