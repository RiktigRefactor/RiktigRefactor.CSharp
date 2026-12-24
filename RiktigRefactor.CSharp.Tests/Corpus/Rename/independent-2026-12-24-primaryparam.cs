// ATTACK a Count
// ATTACK b Name
// ATTACK c value
// ATTACK d field
using System;
class C(int /*@a*//*@c*//*@d*/count, string /*@b*/name)
{
    public int Count => count;
    public string Name { get; } = name + "!";
    public int Twice { get => count * 2; set => count = value; }
    public int F { get => field + count; set => field = value; }
    public string Show() => count + name;
}
class P
{
    static void Main()
    {
        var c = new C(count: 3, name: "n");
        c.Twice = 8; c.F = 1;
        Console.WriteLine(c.Count + c.Name + c.Twice + c.F + c.Show());
    }
}
