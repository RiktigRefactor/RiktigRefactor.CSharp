class Program
{
    static int Pick(bool isNew)
    {
        System.Func<int> later = () => 0;
        if (isNew)
        {
            later = () => /*[*/isNew/*]*/ ? 1 : 2;
        }

        isNew = false;
        return later();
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
