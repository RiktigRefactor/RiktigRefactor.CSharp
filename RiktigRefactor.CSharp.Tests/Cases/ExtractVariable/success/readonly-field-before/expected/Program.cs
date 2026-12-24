using System;

class Report
{
    readonly string title;
    int lines;

    public Report(string title) => this.title = title;

    int Next() => ++lines;

    public string Write()
    {
        var value = Next().ToString();
        return string.Concat(title, value);
    }
}

class Program
{
    static void Main()
    {
        var text = new Report("Line ").Write();
        if (text != "Line 1")
        {
            throw new Exception("Got " + text);
        }
    }
}
