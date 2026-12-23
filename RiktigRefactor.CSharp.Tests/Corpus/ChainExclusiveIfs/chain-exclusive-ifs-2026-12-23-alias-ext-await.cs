// ATTACK a -
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
static class X
{
    public static TaskAwaiter GetAwaiter(this in int x) { Unsafe.AsRef(in x) = 2; return Task.CompletedTask.GetAwaiter(); }
}
class P
{
    static void M0(int v)
    {
        /*@a*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            v.GetAwaiter().GetResult();
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
    }
    static void Main()
    {
        M0(1); M0(2); M0(0);
    }
}
