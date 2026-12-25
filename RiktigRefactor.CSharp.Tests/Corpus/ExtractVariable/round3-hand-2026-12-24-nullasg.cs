// ATTACK nca V
// ATTACK ncc V
// ATTACK nci V
// ATTACK ncidx V
using System;
class Bx { public int F; public int[] A = new int[2]; public int this[int i] { get => A[i]; set => A[i] = value; } }
static class Program
{
    static int Tick(string s) { Console.WriteLine("tick " + s); return 1; }
    static void Run(Bx? nb)
    {
        nb?.F = /*[nca*/Tick("nca")/*]nca*/;
        nb?.F += /*[ncc*/Tick("ncc")/*]ncc*/;
        nb?[Tick("i")] = /*[nci*/Tick("nci")/*]nci*/;
        nb?.A[/*[ncidx*/Tick("ncidx")/*]ncidx*/] = 5;
    }
    static void Main()
    {
        Run(null);
        Run(new Bx());
    }
}
