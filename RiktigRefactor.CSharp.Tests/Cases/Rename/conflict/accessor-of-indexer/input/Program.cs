class Tens
{
    public int this[int index] => index * 10;

    public int /*|*/Get(int index) => index;
}

class Program
{
    static void Main()
    {
        if (new Tens().Get(2) != 2 || new Tens()[2] != 20)
        {
            throw new System.Exception("The method and the indexer give different numbers.");
        }
    }
}
