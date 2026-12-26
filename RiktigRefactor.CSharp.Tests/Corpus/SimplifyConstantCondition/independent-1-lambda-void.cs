// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
using System.Threading.Tasks;
class P
{
    static void M(Action a) => Console.WriteLine("action");
    static void M(Func<int> f) => Console.WriteLine("func");
    static void G<T>(Func<T> f) => Console.WriteLine(typeof(T));
    static void G(Action f) => Console.WriteLine("void");
    static void Main()
    {
        M(() => { /*@a*/if (false) return; throw new Exception(); });
        G(() => { /*@b*/if (false) { return; } throw new Exception(); });
        try { Task.Run(() => { /*@c*/if (false) return; throw new Exception("t"); }).Wait(); } catch (Exception e) { Console.WriteLine(e.GetType()); }
        M(() => { /*@d*/if (true) { throw new Exception(); } else { return; } });
    }
}
