class Program
{
    static int Pick(bool isNew)
    {
        System.Action change = () => isNew = false;
        if (isNew)
        {
            change();
            return /*[*/isNew/*]*/ ? 1 : 2;
        }

        return 3;
    }

    static void Main()
    {
        Check(Pick(true), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
