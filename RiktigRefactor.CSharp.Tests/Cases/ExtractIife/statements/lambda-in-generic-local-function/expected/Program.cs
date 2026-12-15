using System;

class Program
{
    static void Main()
    {
        Func<int, int> Make<U>()
        {
            Func<int, int> f;
            f = ((Func<Func<int, int>>)(static () =>
            {
                Func<int, int> f;
                f = v => v + 1;
                return f;
            }))();
            return f;
        }

        if (ReferenceEquals(Make<int>(), Make<int>()))
        {
            throw new Exception("A lambda in a generic local function should make a new delegate each time it runs.");
        }
    }
}
