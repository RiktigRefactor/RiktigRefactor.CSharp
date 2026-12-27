class Program
{
    static bool Next(out int count)
    {
        count = 7;
        return true;
    }

    static int Pick(int count)
    {
        if (count == 1 && Next(out count))
        {
            return /*[*/count == 1/*]*/ ? 1 : 2;
        }

        return 3;
    }

    static void Main()
    {
        Check(Pick(1), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
