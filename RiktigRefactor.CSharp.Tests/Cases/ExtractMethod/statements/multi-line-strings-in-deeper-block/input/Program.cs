using System;

class Program
{
    static string Text = "";

    static void Main()
    {
        foreach (var number in new[] { 1 })
        {
            if (number == 1)
            {
                /*[*/var name = "Ada";
                var raw = """
                    Dear
                      reader
                    """;
                var letter = $@"Hello
                {name},";
                if (raw.Length > 0)
                {
                    Text = raw + letter;
                }/*]*/
            }
        }

        if (Text.ReplaceLineEndings("|") != "Dear|  readerHello|                Ada,")
        {
            throw new Exception(Text);
        }
    }
}
