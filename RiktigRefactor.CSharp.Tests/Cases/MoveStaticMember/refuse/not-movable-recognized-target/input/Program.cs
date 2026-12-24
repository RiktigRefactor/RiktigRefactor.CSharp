namespace System.Runtime.CompilerServices
{
    static class Helpers
    {
    }
}

class Program
{
    static int /*|*/Size() => 3;

    static void Main()
    {
        if (Size() != 3)
        {
            throw new System.Exception("The member gives the same as before.");
        }
    }
}
