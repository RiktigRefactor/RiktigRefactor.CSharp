using System.Collections.Generic;

class Program
{
    static List<string> Log = new();

    static int Pick(bool flag)
    {
        var result = 0;
        if (flag)
        {
            result = 1;
        }
        else
        {
            result = 2;
            Log.Add("else");
        }
        return /*|*/result;
    }

    static void Main()
    {
        if (Pick(true) != 1 || Pick(false) != 2 || string.Join(",", Log) != "else")
        {
            throw new System.Exception("Expected 1, 2 and else.");
        }
    }
}
