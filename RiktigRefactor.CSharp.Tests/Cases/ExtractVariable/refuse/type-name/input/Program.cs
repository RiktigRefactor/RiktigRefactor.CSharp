class Program
{
    static void Main()
    {
        var parsed = /*[*/System.Convert/*]*/.ToInt32("3");
        if (parsed != 3)
        {
            throw new System.Exception("The text is 3.");
        }
    }
}
