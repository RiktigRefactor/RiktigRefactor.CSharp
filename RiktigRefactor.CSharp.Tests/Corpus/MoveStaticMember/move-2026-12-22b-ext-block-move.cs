// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
// ATTACK g QE
// ATTACK h QE
using System;
public static class P
{
    extension(int x)
    {
        public int /*@a*/Twice() => 2 * x;
        public static int /*@b*/Zero() => 0;
        public int /*@c*/Half => x / 2;
        public static int /*@d*/One => 1;
    }
    extension<T>(T t)
    {
        public string /*@e*/Name() => typeof(T).Name;
    }
    public static int /*@f*/Plain(int x) => x + 1;
    public static int /*@g*/Old(this int x) => x + 2;
    public static int /*@h*/Thrice(this long x) => 3;
}
public static class Q { }
public static class QE
{
    extension(int x)
    {
        public int Old2() => -1;
        public int Thrice() => -3;
    }
}
class Prog
{
    static void Main() { Console.WriteLine(5.Twice() + int.Zero() + 5.Half + int.One + 5.Name() + P.Plain(1) + 5.Old() + 5.Thrice()); }
}
