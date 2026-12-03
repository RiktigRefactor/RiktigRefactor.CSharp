class Program
{
    static string trace = "";

    static int Step(string name)
    {
        trace += name;
        return 1;
    }

    static void Main()
    {
        var dead = 0;
        Step("A");
        /*|*/dead = 5;
        Step("B");
        if (trace != "AB")
        {
            throw new System.Exception("Expected trace AB but was " + trace + ".");
        }
    }
}
