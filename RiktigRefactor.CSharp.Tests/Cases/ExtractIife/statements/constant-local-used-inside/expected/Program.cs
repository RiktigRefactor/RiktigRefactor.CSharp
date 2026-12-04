using System;

class Program
{
    static void Main()
    {
        const string prefix = "a";
        object whole = "ab";
        ((Action<object>)(static (whole) =>
        {
            object joined = prefix + "b";
            Console.WriteLine(ReferenceEquals(whole, joined));
        }))(whole);
    }
}
