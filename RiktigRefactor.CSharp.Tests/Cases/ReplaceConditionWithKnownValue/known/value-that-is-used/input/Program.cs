class Program
{
    static string Show(bool isNew)
    {
        if (isNew)
        {
            object shown = /*[*/!isNew/*]*/;
            return shown.ToString() + isNew;
        }

        return "";
    }

    static void Main()
    {
        Check(Show(true), "FalseTrue");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
