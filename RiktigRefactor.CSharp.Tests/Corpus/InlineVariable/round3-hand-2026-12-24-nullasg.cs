// ATTACK nca -
// ATTACK ncc -
// ATTACK nci -
using System;
class Bx { public int F; public int[] A = new int[2]; public int this[int i] { get => A[i]; set => A[i] = value; } }
static class Program
{
    static int Tick(string s) { Console.WriteLine("tick " + s); return 1; }
    static void Run(Bx? nb)
    {
        var /*@nca*/a = Tick("nca");
        nb?.F = a;
        var /*@ncc*/c = Tick("ncc");
        nb?.F += c;
        var /*@nci*/i = Tick("nci");
        nb?.A[i] = 5;
    }
    static void Main()
    {
        Run(null);
        Run(new Bx());
    }
}
