using System;

class A
{
    public int Foo() => 1;
}

class B
{
    public static implicit operator A(B b) => new A();
}

class Base
{
    public string M(Func<A, int> f) => "base";
}

class Derived : Base
{
    public string M(Func<B, int> f) => "derived";
}

class Program
{
    static void Main()
    {
        var d = new Derived();
        var chosen = d.M(x => /*[*/x.Foo()/*]*/);
        if (chosen != "base")
        {
            throw new Exception($"The lambda only fits Base.M, but {chosen} was chosen.");
        }
    }
}
