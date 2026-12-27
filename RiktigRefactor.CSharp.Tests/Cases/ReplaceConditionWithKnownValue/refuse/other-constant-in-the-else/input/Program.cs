class Program
{
    static int Pick(int count)
    {
        if (count == 1)
        {
            return 1;
        }
        else
        {
            return /*[*/count == 2/*]*/ ? 2 : 3;
        }
    }

    static void Main()
    {
        Check(Pick(2), 2);
        Check(Pick(3), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
