// ATTACK arrnew V
// ATTACK arroob V
// ATTACK fldnew V
// ATTACK arrcall V
// ATTACK fldcall V
// ATTACK arrtuple V
// ATTACK reffld V
// ATTACK cov V
// ATTACK propnull V
// ATTACK idxnull V
using System;
using System.Collections.Generic;
struct S
{
    public int A, B;
    public S(int a, int b) { A = a; B = b; }
}
class Hold { public S F; public int P { get; set; } }
static class Program
{
    static int Tick(string s) { Console.WriteLine("tick " + s); return 1; }
    static S Make(int a) => new S(a, a);
    static void Try(string name, Action a)
    {
        try { a(); }
        catch (Exception e) { Console.WriteLine(name + " " + e.GetType().Name); }
    }
    static void ArrNew(S[]? arr)
    {
        arr![0] = new S(Tick("an1"), /*[arrnew*/Tick("an2")/*]arrnew*/);
    }
    static void ArrOob(S[] arr)
    {
        arr[9] = new S(Tick("ao1"), /*[arroob*/Tick("ao2")/*]arroob*/);
    }
    static void FldNew(Hold? h)
    {
        h!.F = new S(Tick("fn1"), /*[fldnew*/Tick("fn2")/*]fldnew*/);
    }
    static void ArrCall(S[]? arr)
    {
        arr![0] = Make(/*[arrcall*/Tick("ac")/*]arrcall*/);
    }
    static void FldCall(Hold? h)
    {
        h!.F = Make(/*[fldcall*/Tick("fc")/*]fldcall*/);
    }
    static void ArrTuple((int, int)[]? arr)
    {
        arr![0] = (Tick("at1"), /*[arrtuple*/Tick("at2")/*]arrtuple*/);
    }
    static void RefFld(Hold? h)
    {
        ref S r = ref h!.F;
        r = Make(/*[reffld*/Tick("rf")/*]reffld*/);
    }
    static void Cov(object[] arr)
    {
        arr[0] = Convert.ToString(/*[cov*/Tick("cov")/*]cov*/)!;
    }
    static void PropNull(Hold? h)
    {
        h!.P = Tick("pn1") + /*[propnull*/Tick("pn2")/*]propnull*/;
    }
    static void IdxNull(List<int>? l)
    {
        l![Tick("in1")] = /*[idxnull*/Tick("in2")/*]idxnull*/;
    }
    static void Main()
    {
        Try("arrnew", () => ArrNew(null));
        Try("arroob", () => ArrOob(new S[1]));
        Try("fldnew", () => FldNew(null));
        Try("arrcall", () => ArrCall(null));
        Try("fldcall", () => FldCall(null));
        Try("arrtuple", () => ArrTuple(null));
        Try("reffld", () => RefFld(null));
        Try("cov", () => Cov(new Uri[1]));
        Try("propnull", () => PropNull(null));
        Try("idxnull", () => IdxNull(null));
    }
}
