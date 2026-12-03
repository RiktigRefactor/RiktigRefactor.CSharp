class Base
{
    public virtual int /*|*/Twice(int x, int y)
    {
        return (x + y) * 2;
    }
}

class Derived : Base
{
    public override int Twice(int x, int y)
    {
        return (x + y) * 3;
    }
}

class Program
{
    static void Main()
    {
        Check(new Derived().Twice(1, 2), 9);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
