// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
enum Color { Red, Green }
class Box
{
    public static string Make() => "static Make";
    public string Name = "inst";
    public static string Kind => "static Kind";
}
static class Ext
{
    public static string Make(this Box b, int i = 0) => "ext Make";
}
class P
{
    static void T(object s) => Console.WriteLine(s);
    static void A(bool c)
    {
        if (c)
        {
            Color Color = Color.Green;
            T(Color);
        }
        else
        {
            T("e");
        }
        /*@a*/T(Color.Red);
    }
    static void B(bool c)
    {
        if (c)
        {
            Box Box = new Box();
            T(Box.Name);
        }
        else
        {
            T("e");
        }
        /*@b*/T(Box.Make());
    }
    static void C(bool c)
    {
        if (c)
        {
            T("t");
        }
        else
        {
            var Console = new Fake();
            Console.WriteLine("fake used");
        }
        /*@c*/Console.WriteLine("real?");
    }
    static void D(bool c)
    {
        if (c)
        {
            T("t");
        }
        else
        {
            string T = "shadow";
            System.Console.WriteLine(T);
        }
        /*@d*/System.Console.WriteLine(nameof(T) + typeof(Box).Name + Box.Kind);
    }
    class Fake { public void WriteLine(string s) => System.Console.WriteLine("FAKE " + s); }
    static void Main() { foreach (var c in new[] { true, false }) { A(c); B(c); C(c); D(c); } }
}
