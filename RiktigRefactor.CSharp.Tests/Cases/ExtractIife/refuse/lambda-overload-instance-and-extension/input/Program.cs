using System;

class A
{
    public int Foo() => 1;
}

class B
{
    public static implicit operator A(B b) => new A();
}

class D
{
    public string M(Func<B, int> f) => "instance";
}

static class Extensions
{
    public static string M(this D d, Func<A, int> f) => "extension";
}

class Program
{
    static void Main()
    {
        var d = new D();
        var chosen = d.M(x => /*[*/x.Foo()/*]*/);
        if (chosen != "extension")
        {
            throw new Exception($"The lambda only fits the extension, but the {chosen} method was chosen.");
        }
    }
}
