using System;
using System.Collections.Generic;
using System.Linq;

class Button
{
    IEnumerable<Action> _handlers = [];

    void Handle()
    {
    }

    void Add()
    {
        /*[*/_handlers = _handlers.Append(() => Handle());/*]*/
    }

    static void Main()
    {
        var button = new Button();
        button.Add();
        button.Add();
        if (button._handlers.Distinct().Count() != 1)
            throw new Exception("the handlers are no longer equal");
    }
}
