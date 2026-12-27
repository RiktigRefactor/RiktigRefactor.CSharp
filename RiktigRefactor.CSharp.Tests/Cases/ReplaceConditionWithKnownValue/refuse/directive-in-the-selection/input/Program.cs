class Program
{
    static int Pick(bool isNew, bool isOpen)
    {
        if (!isNew)
        {
            return /*[*/isNew
#pragma warning disable CS0162
                && isOpen/*]*/ ? 1 : 2;
        }

        return 3;
    }

    static void Main()
    {
        Check(Pick(false, true), 2);
        Check(Pick(true, true), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
