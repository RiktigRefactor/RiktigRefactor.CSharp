using System;
using System.Collections.Generic;

class Button
{
    readonly int id = 7;

    public void Wire(List<Func<int>> handlers)
    {
        Extracted(handlers);
    }

    private void Extracted(List<Func<int>> handlers)
    {
        var offset = handlers.Count + 1;
        handlers.Add(() => offset);
        handlers.Add(() => id);
    }
}

class Program
{
    static void Main()
    {
        var button = new Button();
        var handlers = new List<Func<int>>();
        button.Wire(handlers);
        button.Wire(handlers);
        if (handlers[0].Target != handlers[1].Target || handlers[1] == handlers[3] || handlers[2]() != 3)
        {
            throw new Exception("Each call makes an object for `offset` and `this`, and both handlers are methods of it.");
        }
    }
}
