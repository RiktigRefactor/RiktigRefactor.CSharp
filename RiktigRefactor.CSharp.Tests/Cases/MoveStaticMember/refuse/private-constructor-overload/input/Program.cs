using System;

class Source
{
    readonly string kind;

    public Source(object value) => kind = "public";

    Source(int value) => kind = "private";

    public override string ToString() => kind;

    public static string /*|*/Describe() => new Source(1).ToString();
}

class Target
{
}

class Program
{
    static void Main() => Console.WriteLine(Source.Describe());
}
