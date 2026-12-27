class Program
{
    static object Pick(bool isFirst, int tax)
    {
        object found = "none";
        if (isFirst)
        {
            found = tax;
        }

        return found;
    }

    static void Main()
    {
        Check(Pick(true, 7), 7);
        Check(Pick(true, 7).GetType(), typeof(int));
        Check(Pick(false, 7), "none");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
