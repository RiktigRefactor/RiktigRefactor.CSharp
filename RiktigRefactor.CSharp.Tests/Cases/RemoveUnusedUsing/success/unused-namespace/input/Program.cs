using System;
/*|*/using System.Text;
using System.Globalization;

class Program
{
    static void Main()
    {
        var text = (3.5).ToString(CultureInfo.InvariantCulture);
        if (text != "3.5")
        {
            throw new Exception("Expected 3.5.");
        }
    }
}
