class Table
{
    public static readonly int Size;

    static Table()
    {
        /*[*/Size = 12;/*]*/
    }
}

class Program
{
    static void Main()
    {
        if (Table.Size != 12)
        {
            throw new System.Exception("The size should be 12.");
        }
    }
}
