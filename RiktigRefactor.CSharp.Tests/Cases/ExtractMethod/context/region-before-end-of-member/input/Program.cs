class Program
{
    static int Twice(int value)
    {
        var twice = /*[*/value * 2/*]*/;
        #region result
        return twice;
        #endregion
    }

    static void Main()
    {
        if (Twice(4) != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
