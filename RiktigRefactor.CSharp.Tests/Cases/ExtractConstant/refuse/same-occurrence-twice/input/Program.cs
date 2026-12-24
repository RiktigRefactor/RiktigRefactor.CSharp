class Program
{
    static void Main()
    {
        var size = 1;
        size += /*[*//*additionalOccurrences:[*/5/*additionalOccurrences:]*//*]*/;
        if (size != 6)
        {
            throw new System.Exception("1 plus 5 is 6.");
        }
    }
}
