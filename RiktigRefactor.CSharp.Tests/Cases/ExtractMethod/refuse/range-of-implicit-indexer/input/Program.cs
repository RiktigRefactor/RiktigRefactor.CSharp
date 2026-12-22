using System;

class Text
{
    public int Reads;

    public int Length
    {
        get
        {
            Reads++;
            return 5;
        }
    }

    public Text Slice(int start, int length) => this;
}

class Program
{
    static void Main()
    {
        var text = new Text();
        var part = text[/*[*/1..3/*]*/];
        if (part.Reads != 0)
        {
            throw new Exception("The length should not be read.");
        }
    }
}
