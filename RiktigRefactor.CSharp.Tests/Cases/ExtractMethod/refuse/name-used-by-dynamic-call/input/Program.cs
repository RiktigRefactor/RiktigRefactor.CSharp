using System;
using Microsoft.CSharp.RuntimeBinder;

class Meter
{
    readonly int _level = 1;

    public int Read(int offset)
    {
        return /*[*/_level + offset/*]*/;
    }
}

class Program
{
    static void Main()
    {
        dynamic meter = new Meter();
        try
        {
            meter.Extracted(5);
            throw new Exception("The call should fail.");
        }
        catch (RuntimeBinderException exception) when (exception.Message.Contains("does not contain a definition", StringComparison.Ordinal))
        {
        }
    }
}
