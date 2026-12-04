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
        Console.WriteLine(new Account().Balance);
    }
}
