// ATTACK arrnew -
// ATTACK fldnew -
// ATTACK arrdef -
using System;
struct S
{
    public int A, B;
    public S(int a, int b) { A = a; B = b; }
}
class Hold { public S F; }
static class Program
{
    static int Tick(string s) { Console.WriteLine("tick " + s); return 1; }
    static void Try(string name, Action a)
    {
        try { a(); }
        catch (Exception e) { Console.WriteLine(name + " " + e.GetType().Name); }
    }
    static void ArrNew(S[]? arr)
    {
        var /*@arrnew*/v = Tick("an2");
        arr![0] = new S(1, v);
    }
    static void FldNew(Hold? h)
    {
        var /*@fldnew*/v = Tick("fn2");
        h!.F = new S(1, v);
    }
    static void ArrDef(S[]? arr, int a, int z)
    {
        var /*@arrdef*/v = a / z;
        arr![0] = new S(1, v);
    }
    static void Main()
    {
        Try("arrnew", () => ArrNew(null));
        Try("fldnew", () => FldNew(null));
        Try("arrdef", () => ArrDef(null, 1, 0));
    }
}
