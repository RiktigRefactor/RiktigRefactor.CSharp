using System;

class Program
{
    static int balance = 100;

    static string Withdraw(in int before)
    {
        var /*|*/start = before;
        balance -= 30;
        return start + " to " + (start - 30);
    }

    static void Main()
    {
        var text = Withdraw(in balance);
        if (text != "100 to 70")
        {
            throw new Exception(text);
        }
    }
}
