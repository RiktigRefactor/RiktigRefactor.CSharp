class Program
{
    static void Main()
    {
        /*[*/var name = Platform.Name();/*]*/
        if (name != "other")
        {
            throw new System.Exception("The name should be other.");
        }
    }
}
