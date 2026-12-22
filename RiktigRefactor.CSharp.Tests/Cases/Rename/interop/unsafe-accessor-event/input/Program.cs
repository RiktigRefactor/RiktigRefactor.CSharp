using System;
using System.Runtime.CompilerServices;

class Bell
{
    event Action? /*|*/Rung;

    public void Ring() => Rung?.Invoke();
}

class Program
{
    [UnsafeAccessor(UnsafeAccessorKind.Method)]
    static extern void add_Rung(Bell bell, Action? handler);

    static void Main()
    {
        var count = 0;
        var bell = new Bell();
        add_Rung(bell, () => count++);
        bell.Ring();
        if (count != 1)
            throw new Exception("the handler was not called");
    }
}
