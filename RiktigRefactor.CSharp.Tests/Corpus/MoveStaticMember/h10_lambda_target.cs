// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
using System;
static class S {
    public static Func<int> /*@1*/Aa() => () => 1;
    public static Func<int> Bb() => () => 2;
    public static Func<int> /*@2*/Cc() => static () => 3;
    public static int /*@3*/Dd(int n) { Func<int, int> f = x => x + n; return f(1); }
}
static class T { public static Func<int> Tt() => () => 4; }
static class Program { static void Main() {
    Console.WriteLine(ReferenceEquals(S.Aa().Target, S.Bb().Target)); Console.WriteLine(ReferenceEquals(S.Aa().Target, T.Tt().Target));
    Console.WriteLine(ReferenceEquals(S.Cc().Target, S.Bb().Target)); Console.WriteLine(ReferenceEquals(S.Cc().Target, T.Tt().Target)); Console.WriteLine(S.Dd(1)); } }
