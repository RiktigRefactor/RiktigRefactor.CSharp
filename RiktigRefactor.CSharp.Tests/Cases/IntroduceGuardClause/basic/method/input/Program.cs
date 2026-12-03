using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static void Ship(List<string> shipped, string order, bool paid)
    {
        shipped.Add("checked " + order);
        /*|*/if (paid)
        {
            shipped.Add("shipped " + order);
            shipped.Add("notified " + order);
        }
    }

    static void Main()
    {
        var shipped = new List<string>();
        Ship(shipped, "a", true);
        Ship(shipped, "b", false);
        Check(string.Join(",", shipped), "checked a,shipped a,notified a,checked b");
    }

    static void Check(string actual, string expected)
    {
        if (actual.Replace("\r\n", "\n") != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
