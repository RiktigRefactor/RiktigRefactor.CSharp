// ATTACK 1 T
using System;
static class S
{
    public static Func<int> /*@1*/One() => () => 1;
    public static Func<int> Two() => () => 2;
}
static class T { }
static class Program
{
    static void Main() => Console.WriteLine(ReferenceEquals(S.One().Target, S.Two().Target));
}
