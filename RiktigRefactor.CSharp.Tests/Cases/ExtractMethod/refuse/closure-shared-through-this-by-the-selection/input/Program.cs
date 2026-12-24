using System;

class Button
{
    readonly int id = 7;

    public void Wire(int offset, Action<Func<int>> subscribe)
    {
        subscribe(() => offset + id);
        /*[*/subscribe(() => id);/*]*/
    }
}

class Program
{
    static void Main()
    {
        object first = null;
        var isSameTarget = false;
        new Button().Wire(1, handler =>
        {
            isSameTarget = ReferenceEquals(first, handler.Target);
            first = handler.Target;
        });
        if (!isSameTarget)
        {
            throw new Exception("The lambdas are methods of one object.");
        }
    }
}
