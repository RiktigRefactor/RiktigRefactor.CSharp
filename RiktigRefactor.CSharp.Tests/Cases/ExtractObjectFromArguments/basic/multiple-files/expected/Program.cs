class Program
{
    static void Main()
    {
        Check(Geometry.Area(2, 5), 10);
        Check(new Geometry().Scaled(new Size(3, 4), 2), 24);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
