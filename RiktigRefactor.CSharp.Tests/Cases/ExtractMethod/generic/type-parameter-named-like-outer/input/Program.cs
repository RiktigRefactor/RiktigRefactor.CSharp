#pragma warning disable CS8387
using System;

class Program
{
    static string Pair<T>()
    {
        string Inner<T>()
        {
            /*[*/Func<string> name = () => typeof(T).Name;/*]*/
            return name();
        }

        return Inner<int>();
    }

    static void Main()
    {
        if (Pair<string>() != "Int32")
        {
            throw new Exception("The name should be Int32.");
        }
    }
}
