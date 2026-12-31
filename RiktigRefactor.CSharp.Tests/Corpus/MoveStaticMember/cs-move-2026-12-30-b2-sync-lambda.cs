// ATTACK a Q
using System; using System.Threading; using System.Runtime.CompilerServices;
class P
{
    public static Func<bool> /*@a*/F() => [MethodImpl(MethodImplOptions.Synchronized)] () => Monitor.IsEntered(typeof(P));
    static void Main() { Console.WriteLine(F()()); }
}
class Q { }
