class Program
{
    static int Pick(long count)
    {
        if (count == 'a')
        {
            return /*[*/count == 98/*]*/ ? 1 : 2;
        }

        return 3;
    }

    static void Main()
    {
        Check(Pick('a'), 2);
        Check(Pick(98), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
