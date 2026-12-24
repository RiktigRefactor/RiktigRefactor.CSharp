using System;

static class Factory
{
    public static Func<int> /*keep:|*/Make() => () => 1;

    public static Func<int> /*|*/Build() => () => 1;
}

class Program
{
    static void Main()
    {
        if (ReferenceEquals(Factory.Make(), Factory.Build()))
        {
            throw new Exception("the delegates are shared");
        }
    }
}
