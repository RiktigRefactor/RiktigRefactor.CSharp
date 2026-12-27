class Program
{
    static bool IsNew = true;

    static void Change() => IsNew = false;

    static int Pick()
    {
        if (IsNew)
        {
            Change();
            return /*[*/IsNew/*]*/ ? 1 : 2;
        }

        return 3;
    }

    static void Main()
    {
        Check(Pick(), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
