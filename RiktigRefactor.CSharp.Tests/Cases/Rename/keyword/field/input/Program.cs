using System;

class Account
{
    int /*|*/balance = 3;

    public int Balance => balance;
}

class Program
{
    static void Main()
    {
        var value = new Account().Balance;
        Console.WriteLine(value);
        if (value != 3)
            throw new Exception("Balance must still read the declared field, got " + value);
    }
}
