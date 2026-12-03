class Program
{
    private const char Separator = '=';
    static void Main()
    {
        var position = "key=value".IndexOf(Separator);
        if (position != 3)
        {
            throw new System.Exception("The separator should be at 3.");
        }
    }
}
