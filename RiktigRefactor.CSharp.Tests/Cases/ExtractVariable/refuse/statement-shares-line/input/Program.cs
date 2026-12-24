class Program
{
    static void Main()
    {
        var three = 3; var four = /*[*/three + 1/*]*/ + 0;
        if (four != 4)
        {
            throw new System.Exception("3 plus 1 is 4.");
        }
    }
}
