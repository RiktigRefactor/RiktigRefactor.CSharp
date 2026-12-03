using System.Collections.Generic;

class Program
{
    static List<string> Log = new();

    static int Pick(bool flag)
    {
        var result = 0;
        if (flag)
        {
            Log.Add("then");
            result = 1;
        }
        else
        {
            Log.Add("else");
            result = 2;
        }
        return /*|*/result;
    }

    static void Main()
    {
        if (Pick(true) != 1 || Pick(false) != 2 || string.Join(",", Log) != "then,else")
        {
            throw new System.Exception("Expected 1, 2 and then,else.");
        }
    }
}
