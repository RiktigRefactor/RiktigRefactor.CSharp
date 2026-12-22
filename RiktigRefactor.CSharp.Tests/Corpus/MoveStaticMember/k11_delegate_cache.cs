// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
using System;
static class S {
    public static int Helper() => 1;
    public static Func<int> /*@1*/Aa() => Helper;
    public static Func<int> Bb() => Helper;
    public static Func<int> /*@2*/Cc() { static int Loc() => 2; return Loc; }
    public static Action<int> /*@3*/Dd() => Console.WriteLine;
    public static Action<int> Ee() => Console.WriteLine;
}
static class T { public static Func<int> Tt() => S.Helper; }
static class Program { static void Main() {
    Console.WriteLine(ReferenceEquals(S.Aa(), S.Bb())); Console.WriteLine(ReferenceEquals(S.Aa(), T.Tt())); Console.WriteLine(S.Aa() == S.Bb()); Console.WriteLine(ReferenceEquals(S.Cc(), S.Cc()));
    Console.WriteLine(ReferenceEquals(S.Dd(), S.Ee())); } }
