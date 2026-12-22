// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
namespace My.System { class Dummy { } }
namespace My
{
    class Action { }
    class Func<A, B> { }
    class P
    {
        static int Twice(int x) => 2 * x;
        static void G<Func>(Func x) { global::System.Console.WriteLine(/*[e*/Twice(x!.GetHashCode() * 0 + 1)/*]e*/); }
        static void Main()
        {
            int n = 1;
            global::System.Console.WriteLine(/*[a*/Twice(n)/*]a*/);
            /*[b*/n = Twice(n);/*]b*/
            int Func = 3, Action = 4, System = 5;
            global::System.Console.WriteLine(/*[c*/Twice(Func + Action + System)/*]c*/);
            /*[d*/Func = Twice(Action); System++;/*]d*/
            global::System.Console.WriteLine(Func + System);
            G(1);
            Func<int, int> q = new Func<int, int>();
            /*[f*/global::System.Console.WriteLine(q.GetType().Name + n);/*]f*/
        }
    }
}
