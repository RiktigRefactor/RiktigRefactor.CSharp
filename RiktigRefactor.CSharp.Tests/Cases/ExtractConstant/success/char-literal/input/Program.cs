class Program
{
    static void Main()
    {
        var position = "key=value".IndexOf(/*[*/'='/*]*/);
        if (position != 3)
        {
            throw new System.Exception("The separator should be at 3.");
        }
    }
}
