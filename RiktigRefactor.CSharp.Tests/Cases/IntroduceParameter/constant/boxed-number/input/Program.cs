class Program
{
    static object Pick(bool isFirst)
    {
        object found = "none";
        if (isFirst)
        {
            found = /*[*/7/*]*/;
        }

        return found;
    }

    static void Main()
    {
        Check(Pick(true), 7);
        Check(Pick(true).GetType(), typeof(int));
        Check(Pick(false), "none");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
