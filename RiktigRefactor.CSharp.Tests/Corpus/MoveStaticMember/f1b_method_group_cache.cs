// ATTACK 1 T
using System;
static class S
{
    public static int Helper() => 1;
    public static Func<int> /*@1*/One() => Helper;
    public static Func<int> Two() => Helper;
}
static class T { }
static class Program
{
    static void Main() => Console.WriteLine(ReferenceEquals(S.One(), S.Two()));
}
