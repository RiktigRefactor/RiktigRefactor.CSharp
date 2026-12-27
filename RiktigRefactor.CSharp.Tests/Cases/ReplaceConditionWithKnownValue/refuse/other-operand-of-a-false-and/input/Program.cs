class Program
{
    static int Pick(bool isNew, bool isOpen)
    {
        if (isNew && isOpen)
        {
            return 1;
        }

        return /*[*/isNew/*]*/ ? 2 : 3;
    }

    static int PickInElse(bool isNew, bool isOpen)
    {
        if (isNew && isOpen)
        {
            return 1;
        }
        else
        {
            return isNew ? 2 : 3;
        }
    }

    static void Main()
    {
        Check(Pick(true, false), 2);
        Check(PickInElse(true, false), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
