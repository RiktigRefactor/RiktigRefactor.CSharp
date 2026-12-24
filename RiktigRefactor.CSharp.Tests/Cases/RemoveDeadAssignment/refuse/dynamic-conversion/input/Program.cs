using System;
using Microsoft.CSharp.RuntimeBinder;

class Program
{
    static void Assign(dynamic value)
    {
        int /*|*/scratch = value;
    }

    static void Main()
    {
        try
        {
            Assign("text");
        }
        catch (RuntimeBinderException)
        {
            return;
        }

        throw new Exception("the conversion did not fail");
    }
}
