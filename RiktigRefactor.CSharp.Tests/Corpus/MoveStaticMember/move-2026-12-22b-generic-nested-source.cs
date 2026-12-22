// ATTACK a Q --allow-delegate-identity-changes
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
// ATTACK g Q
using System;
class Outer<T>
{
    public static string Name() => typeof(T).Name;
    public enum Kind { A, B }
    public class P : Base<T>
    {
        public static Func<int> /*@a*/A() => () => 1;
        public static int /*@b*/x;
        public static int /*@c*/X { get; set; }
        public static event Action? /*@d*/Ev;
        public static string /*@e*/E() => Name();
        public static string /*@f*/F() => Kind.B.GetType().ToString();
        public static string /*@g*/G() => Inherited();
        public const int /*@h*/K = 3;
    }
}
class Base<T> { public static string Inherited() => typeof(T).Name; }
class Q { }
class Prog
{
    static void Main()
    {
        Console.WriteLine(Outer<int>.P.A() == Outer<string>.P.A());
        Outer<int>.P.x = 1; Outer<string>.P.x = 2; Console.WriteLine(Outer<int>.P.x);
        Outer<int>.P.X = 1; Outer<string>.P.X = 2; Console.WriteLine(Outer<int>.P.X);
        Outer<int>.P.Ev += () => { };
        Console.WriteLine(Outer<int>.P.E() + Outer<string>.P.E());
        Console.WriteLine(Outer<int>.P.F() + Outer<string>.P.F());
        Console.WriteLine(Outer<int>.P.G() + Outer<string>.P.G());
    }
}
