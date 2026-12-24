using System;
using System.Runtime.CompilerServices;

class Sink : System.Collections.IEnumerable
{
    public void Add(in int points) => Unsafe.AsRef(in points) = 1;

    public System.Collections.IEnumerator GetEnumerator() => throw new NotSupportedException();
}

class Program
{
    static int Run(int points)
    {
        /*[*/_ = new Sink { points };/*]*/
        return points;
    }

    static void Main()
    {
        if (Run(0) != 1)
        {
            throw new Exception("points " + Run(0));
        }
    }
}
