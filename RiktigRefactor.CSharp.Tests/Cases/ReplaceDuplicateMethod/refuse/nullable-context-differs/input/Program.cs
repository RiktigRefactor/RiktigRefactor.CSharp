static partial class Ops
{
    public static int /*keep:|*/Length(string text) => text == null ? 0 : text.Length;
}

class Program
{
    static void Main()
    {
        if (Ops.Size(null) != 0)
        {
            throw new System.Exception("wrong size");
        }
    }
}
