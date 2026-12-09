using System;

class Program
{
    static void Main()
    {
        const string prefix = "a";
        object whole = "ab";
        /*[*/object joined = prefix + "b";
        if (!ReferenceEquals(whole, joined))
        {
            throw new Exception("The constant concatenation should be the same string object");
        }/*]*/
    }
}
