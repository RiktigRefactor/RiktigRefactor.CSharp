// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T
// ATTACK 5 T
// ATTACK 6 T
// ATTACK 7 TB
// ATTACK 8 T
// ATTACK 9 X
// ATTACK 10 T
using System;
static class S {
    public static string /*@1*/Ov(int x) => "S.Ov(int)";
    public static string /*@2*/Op(int x) => "S.Op(int)";
    public static string /*@3*/Grp(string x) => "S.Grp(int)";
    public static string /*@4*/Par(int x) => "S.Par(int)";
    public static string /*@5*/Gen<A>(A x) => "S.Gen<A>";
    public static string /*@6*/Inst(int x) => "S.Inst(int)";
    public static string /*@7*/Bas(int x) => "S.Bas(int)";
    public static string /*@8*/Nm(int x) => "S.Nm(int)";
    public static string /*@9*/Ex(this string s) => "S.Ex(string)";
    public static string /*@10*/Pri(object x) => "S.Pri(object)";
}
class TB { }
class T : TB {
    public static string Ov(long x) => "T.Ov(long)"; public static string CallOv() => Ov(1);
    public static string Op(int x, int y = 0) => "T.Op(int,int)"; public static string CallOp() => Op(1);
    public static string Grp(object x) => "T.Grp(object)"; public static string CallGrp() { Func<string, string> f = Grp; return f("1"); }
    public static string Par(params int[] x) => "T.Par(params)"; public static string CallPar() => Par(1);
    public static string Gen(object x) => "T.Gen(object)"; public static string CallGen() => Gen(1);
    public string Inst(long x) => "T.Inst(long)"; public string CallInst() => Inst(1);
    public static string Bas(long x) => "T.Bas(long)"; public static string CallBas() => Bas(1);
    public static string Nm(long x) => "T.Nm"; public static string CallNm() => nameof(Nm) + nameof(T.Nm);
    [System.Runtime.CompilerServices.OverloadResolutionPriority(1)] public static string Pri(int x) => "T.Pri(int)"; public static string CallPri() => Pri(1);
}
static class X { public static string Ex(this object s) => "X.Ex(object)"; public static string CallEx() => "s".Ex(); }
static class Program { static void Main() {
    Console.WriteLine(S.Ov(1) + T.CallOv() + T.Ov(2)); Console.WriteLine(S.Op(1) + T.CallOp() + T.Op(2)); Console.WriteLine(S.Grp("1") + T.CallGrp());
    Console.WriteLine(S.Par(1) + T.CallPar()); Console.WriteLine(S.Gen(1) + T.CallGen()); Console.WriteLine(S.Inst(1) + new T().CallInst()); Console.WriteLine(S.Bas(1) + T.CallBas());
    Console.WriteLine(S.Nm(1) + T.CallNm()); Console.WriteLine("s".Ex() + X.CallEx() + S.Ex("q")); Console.WriteLine(S.Pri(1) + T.CallPri()); } }
