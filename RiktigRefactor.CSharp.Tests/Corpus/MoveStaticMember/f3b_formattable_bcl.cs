// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T
using System;
static class S
{
    public static IFormattable Text = $"abc";
    public static FormattableString Text2 = $"abc{1}";
    public static object Text3 = (FormattableString)$"abc";
    public static int /*@1*/Count = 7;
    public static FormattableString /*@2*/Mv = $"abc";
    public static IFormattable /*@3*/Mv3 = $"abc";
    public static int /*@4*/Nostore() => 1;
}
static class T { }
static class Program
{
    static void Main() { Console.WriteLine("start"); Console.WriteLine(S.Count); Console.WriteLine("end"); GC.KeepAlive(S.Text); GC.KeepAlive(S.Mv); GC.KeepAlive(S.Mv3); S.Nostore(); }
}
