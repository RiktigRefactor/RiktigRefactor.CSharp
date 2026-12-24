// ATTACK a -
using System;
using System.Collections;
using System.Runtime.CompilerServices;
class L : IEnumerable
{
    public void Add(int v, [CallerArgumentExpression("v")] string e = "") => Console.WriteLine("[" + e + "]=" + v);
    public IEnumerator GetEnumerator() => throw new NotImplementedException();
}
class P
{
    static void Use(L l) { }
    static void Main()
    {
        int a = 1, b = 2;
        if (a > 0)
        {
            Console.WriteLine("pos");
        }
        else
        {
            Console.WriteLine("neg");
        }
        /*@a*/Use(new L { a +
                    b });
    }
}
