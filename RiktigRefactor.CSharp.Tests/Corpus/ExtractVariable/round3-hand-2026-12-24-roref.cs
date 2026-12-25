// ATTACK roref V
// ATTACK roout V
using System;
class C
{
    readonly int _f;
    readonly int _g;
    public int P { get; init; }
    public C()
    {
        M(ref _f);
        Fill(this, out _g);
        P = 1;
    }
    void M(ref int alias)
    {
        Program.Use(_f, /*[roref*/Program.Set(ref alias)/*]roref*/);
    }
    static void Fill(C c, out int g)
    {
        g = 1;
        c.N(ref g);
    }
    void N(ref int alias)
    {
        Program.Use(_g, /*[roout*/Program.Set(ref alias)/*]roout*/);
    }
}
static class Program
{
    public static void Use(int a, int b) { Console.WriteLine($"Use({a},{b})"); }
    public static int Set(ref int a) { a = 9; return 1; }
    static void Main()
    {
        new C();
    }
}
