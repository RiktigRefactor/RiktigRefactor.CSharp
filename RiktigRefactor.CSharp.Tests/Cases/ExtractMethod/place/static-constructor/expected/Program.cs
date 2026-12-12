class Table
{
    public static int Size;

    static Table()
    {
        var rows = 3;
        Size = Extracted(rows);
    }

    private static int Extracted(int rows) => rows * 4;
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
