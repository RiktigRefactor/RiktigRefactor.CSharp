using System;

class Account
{
    public int Balance { get; set => field = value; }

    public static string /*|*/Describe() => "account";
}

class Program
{
    static void Main()
    {
        Console.WriteLine(Account.Describe() + new Account { Balance = 3 }.Balance);
    }
}
