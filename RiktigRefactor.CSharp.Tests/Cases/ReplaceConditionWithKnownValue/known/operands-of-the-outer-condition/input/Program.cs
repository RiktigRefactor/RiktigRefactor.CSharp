class Program
{
    static int Pick(bool isNew, bool isOpen, int? count)
    {
        if (!(isNew || count == null) && isOpen)
        {
            if (/*[*/isNew || !isOpen || count is null/*]*/)
            {
                return 1;
            }

            return 2;
        }

        return 3;
    }

    static void Main()
    {
        Check(Pick(false, true, 5), 2);
        Check(Pick(true, true, 5), 3);
        Check(Pick(false, true, null), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
