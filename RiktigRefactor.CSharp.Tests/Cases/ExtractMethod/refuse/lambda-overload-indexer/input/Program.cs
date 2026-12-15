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
    public string this[Func<B, int> f] => "without extra";

    public string this[Func<A, int> f, int extra = 0] => "with extra";
}

class Program
{
    static void Main()
    {
        var c = new C();
        var chosen = c[x => /*[*/x.Foo()/*]*/];
        if (chosen != "with extra")
        {
            throw new Exception($"The lambda only fits the indexer with extra, but the one {chosen} was chosen.");
        }
    }
}
