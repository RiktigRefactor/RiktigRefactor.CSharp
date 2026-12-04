using System;
using System.Runtime.Versioning;

[RequiresPreviewFeatures]
static class Source
{
    public static int /*|*/First() => 1;
}

static class Target
{
}

class Program
{
    static void Main() => Console.WriteLine(Source.First());
}
