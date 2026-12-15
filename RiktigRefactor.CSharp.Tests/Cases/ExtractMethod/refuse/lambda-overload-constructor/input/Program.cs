using System;

class A
{
    public int Foo() => 1;
}

class B
{
    public static implicit operator A(B b) => new A();
}

class C
{
    public string Chosen;

    public C(Func<B, int> f) => Chosen = "without extra";

    public C(Func<A, int> f, int extra = 0) => Chosen = "with extra";
}

class Program
{
    static void Main()
    {
        var c = new C(x => /*[*/x.Foo()/*]*/);
        if (c.Chosen != "with extra")
        {
            throw new Exception($"The lambda only fits the constructor with extra, but the one {c.Chosen} was chosen.");
        }
    }
}
