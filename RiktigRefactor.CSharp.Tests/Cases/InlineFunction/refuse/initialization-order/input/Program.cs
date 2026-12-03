using System.Collections.Generic;

static class Events
{
    public static List<string> Log = new();
}

class Registry
{
    static Registry()
    {
        Events.Log.Add("initialized");
    }

    public static int Plus(int value) => value + 1;
}

class Program
{
    static void Main()
    {
        var result = Registry./*|*/Plus(1);
        if (result != 2 || string.Join(",", Events.Log) != "initialized")
        {
            throw new System.Exception("The type was not initialized by the call.");
        }
    }
}
