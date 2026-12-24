using System.Text;

class Program
{
    static int Add(StringBuilder log) => log.Append('b').Length;

    static void Main()
    {
        var log = new StringBuilder("a");
        var text = $"{log}{/*[*/Add(log)/*]*/}";
        if (text != "a2")
        {
            throw new System.Exception("The first hole was formatted after the call: " + text + "");
        }
    }
}
