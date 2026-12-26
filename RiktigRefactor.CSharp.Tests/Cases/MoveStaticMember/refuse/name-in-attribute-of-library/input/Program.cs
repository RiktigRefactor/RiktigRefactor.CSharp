using System;
using System.Reflection;

static class Target
{
}

[DefaultMember("Twice")]
class Program
{
    public static int /*|*/Twice(int number) => number * 2;

    static void Main()
    {
        if (Twice(3) != 6 || typeof(Program).GetDefaultMembers().Length != 1)
        {
            throw new Exception("The default member is found by its name.");
        }
    }
}
