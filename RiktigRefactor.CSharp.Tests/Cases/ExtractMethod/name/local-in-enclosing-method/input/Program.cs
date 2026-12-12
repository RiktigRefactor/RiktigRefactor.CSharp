class Program
{
    static void Main()
    {
        var price = 3;
        var total = /*[*/price * 2/*]*/;
        if (total != 6)
        {
            throw new System.Exception("The total should be 6.");
        }
    }
}
