// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    class L : System.Collections.Generic.IEnumerable<int> { public string Last = ""; public void Add(int v, [CallerArgumentExpression("v")] string e = "") { Last = e; } public IEnumerator<int> GetEnumerator() => throw new Exception(); System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => throw new Exception(); }
    static void Show(L l) => Console.WriteLine(l.Last);
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Show([
                n +
                    1]);
        }
        else
        {
            n--;
            Show([
                n +
                    1]);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
