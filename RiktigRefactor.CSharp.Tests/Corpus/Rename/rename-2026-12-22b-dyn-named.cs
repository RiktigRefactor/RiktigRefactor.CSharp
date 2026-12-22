// ATTACK a total
// ATTACK b total
// ATTACK c total
// ATTACK d total
// ATTACK e total
// ATTACK f total
// ATTACK g total
using System;
delegate string Del(int /*@e*/count);
class T
{
    public string M(int /*@a*/count) => "M" + count;
    public static string S(int /*@b*/count, string s = "") => "S" + count;
    public static string S(string /*@g*/text, int z = 0) => "S-text";
    public T() { }
    public T(int /*@c*/count) { Console.WriteLine("ctor " + count); }
    public string this[int /*@d*/count] => "idx" + count;
}
class P
{
    static void Main()
    {
        dynamic d = new T(); dynamic one = 1;
        try { Console.WriteLine(d.M(count: 1)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        try { Console.WriteLine(T.S(count: one)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        try { new T(count: one); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        try { Console.WriteLine(new T()[count: one]); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        Del del = c => "del" + c;
        try { Console.WriteLine(del(count: one)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        try { Console.WriteLine(Local(count: one)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        static string Local(int /*@f*/count) => "local" + count;
    }
}
