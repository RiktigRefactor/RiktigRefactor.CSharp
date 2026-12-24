using System;

class Program
{
    static string trace = "";

    static int Next()
    {
        trace += "N";
        return 7;
    }

    class Resource : IDisposable
    {
        public Resource() => trace += "R";

        public void Dispose() => trace += "D";
    }

    static int Read()
    {
        var /*|*/n = Next();
        using (new Resource())
        {
            return n;
        }
    }

    static void Main()
    {
        Read();
        if (trace != "NRD")
        {
            throw new Exception("trace " + trace);
        }
    }
}
