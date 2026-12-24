static class Kept
{
    public static System.Action /*keep:|*/Writer() => Program.Write;
}

class Program
{
    public static void Write()
    {
    }

    static System.Action /*|*/Writer() => Program.Write;

    static void Main()
    {
        System.Action write = Write;
        if (!ReferenceEquals(write, Writer()))
        {
            throw new System.Exception("The code of this type shares the delegate.");
        }
    }
}
