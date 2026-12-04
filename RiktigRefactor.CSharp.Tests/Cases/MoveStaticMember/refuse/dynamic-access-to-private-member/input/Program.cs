using System;

class Source
{
    static string Secret() => "secret";

    string Hidden() => Secret();

    public static string /*|*/Reveal(object source)
    {
        dynamic bound = source;
        return bound.Hidden();
    }
}

class Target
{
}

class Program
{
    static void Main() => Console.WriteLine(Source.Reveal(new Source()));
}
