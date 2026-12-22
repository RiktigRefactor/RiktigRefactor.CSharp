// ATTACK a Finalize
// ATTACK b Finalize
using System;
class B
{
    protected virtual void /*@a*/Cleanup() { Console.WriteLine("B cleanup"); }
}
class D : B
{
    ~D() { Console.WriteLine("D finalizer"); }
}
class E
{
    public static int N;
    protected void /*@b*/Cleanup() { N++; }
}
class F : E { ~F() { N += 10; } }
class P
{
    static void Make() { new D(); new F(); }
    static void Main()
    {
        Make();
        GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); GC.WaitForPendingFinalizers();
        Console.WriteLine(E.N);
    }
}
