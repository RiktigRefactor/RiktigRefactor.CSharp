using System;

class A
{
    public int Foo() => 1;
}

class B
{
    public static implicit operator A(B b) => new A();
}

class C : System.Collections.IEnumerable
{
    public string Chosen = "";

    public void Add(Func<B, int> f) => Chosen = "without extra";

    public void Add(Func<A, int> f, int extra = 0) => Chosen = "with extra";

    public System.Collections.IEnumerator GetEnumerator() => throw new NotSupportedException();
}

class Program
{
    static void Main()
    {
        var c = new C { x => /*[*/x.Foo()/*]*/ };
        if (c.Chosen != "with extra")
        {
            throw new Exception($"The lambda only fits the Add with extra, but the one {c.Chosen} was chosen.");
        }
    }
}
