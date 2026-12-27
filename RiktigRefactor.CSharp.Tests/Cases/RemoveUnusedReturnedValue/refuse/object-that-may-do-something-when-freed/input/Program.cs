class Program
{
    static (System.IO.MemoryStream, int) Open()
    {
        var stream = new System.IO.MemoryStream();
        return (/*|*/stream, 5);
    }

    static int Score()
    {
        var (stream, number) = Open();
        return number;
    }

    static void Main()
    {
        Check(Score(), 5);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
