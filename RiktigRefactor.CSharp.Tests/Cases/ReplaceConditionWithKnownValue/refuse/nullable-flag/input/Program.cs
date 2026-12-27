class Program
{
    static int Pick(bool? isNew)
    {
        if (isNew == true)
        {
            return 1;
        }
        else
        {
            return /*[*/isNew == false/*]*/ ? 2 : 3;
        }
    }

    static void Main()
    {
        Check(Pick(null), 3);
        Check(Pick(false), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
