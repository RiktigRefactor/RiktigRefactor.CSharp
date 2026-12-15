using System;

class Program
{
    static void Main()
    {
        Func<int, string> Outer<U>()
        {
            Func<int, string> Inner()
            {
                Func<int, string> f;
                /*[*/f = v => v + typeof(U).Name;/*]*/
                return f;
            }

            return Inner();
        }

        if (ReferenceEquals(Outer<int>(), Outer<int>()))
        {
            throw new Exception("A lambda in a function nested in a generic local function should make a new delegate each time it runs.");
        }
    }
}
