class Program
{
    int size;

    static void Main()
    {
        Program empty = null;
        var name = nameof(/*[*/empty.size/*]*/);
        if (name != "size")
        {
            throw new System.Exception("nameof gives the name of the field.");
        }
    }
}
