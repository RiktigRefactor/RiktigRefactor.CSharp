using System;

class Score(int points)
{
    void Set() => points = 1;

    public string Run()
    {
        var result = "";
        /*|*/if (points == 0)
        {
            result += "A";
            Set();
        }
        if (points == 1)
        {
            result += "B";
        }

        return result;
    }
}

class Program
{
    static void Main()
    {
        var result = new Score(0).Run();
        if (result != "AB")
        {
            throw new Exception(result);
        }
    }
}
