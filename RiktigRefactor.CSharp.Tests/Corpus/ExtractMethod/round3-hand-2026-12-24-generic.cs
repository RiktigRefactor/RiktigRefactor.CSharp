// ATTACK gen Extracted
// ATTACK gen2 Extracted
// ATTACK gencls Extracted
using System;
class G
{
    public static Delegate? A, B, C;
    public static void N()
    {
        C = new Func<int>(() => 3);
    }
    public static void M<T>()
    {
        A = new Func<int>(() => 1);
        /*[gen*/B = new Func<int>(() => 2);/*]gen*/
        Console.WriteLine(ReferenceEquals(A.Target, B.Target));
        Console.WriteLine(ReferenceEquals(C!.Target, B.Target));
    }
    public static void M2<T>(T x)
    {
        A = new Func<int>(() => 1);
        /*[gen2*/B = new Func<string>(() => typeof(T).Name);/*]gen2*/
        Console.WriteLine(ReferenceEquals(A.Target, B.Target));
    }
}
class H<T>
{
    public static void M<U>()
    {
        G.A = new Func<int>(() => 1);
        /*[gencls*/G.B = new Func<int>(() => 2);/*]gencls*/
        Console.WriteLine(ReferenceEquals(G.A.Target, G.B.Target));
    }
}
static class Program
{
    static void Main()
    {
        G.N();
        G.M<int>();
        G.M2("s");
        H<int>.M<string>();
    }
}
