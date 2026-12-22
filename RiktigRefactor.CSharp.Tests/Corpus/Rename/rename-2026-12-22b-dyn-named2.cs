// ATTACK a count
// ATTACK b count
using System;
class T
{
    public static string S(int count, string s = "") => "S" + count;
    public static string S(string /*@a*/text, int z = 0) => "S-text";
    public string M(int /*@b*/total) => "M" + total;
}
class P
{
    static void Main()
    {
        dynamic str = "x"; dynamic d = new T();
        try { Console.WriteLine(T.S(count: str)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        try { Console.WriteLine(d.M(count: 1)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
    }
}
