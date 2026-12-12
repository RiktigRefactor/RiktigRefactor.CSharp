class Program
{
    static int Twice(int value)
    {
        var twice = Extracted(value);
        #region result
        return twice;
        #endregion
    }

    private static int Extracted(int value) => value * 2;

    static void Main()
    {
        if (Twice(4) != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
