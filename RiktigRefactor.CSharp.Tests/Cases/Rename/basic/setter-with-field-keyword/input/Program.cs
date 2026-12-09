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
        if (Account.Describe() != "account" || new Account { Balance = 3 }.Balance != 3)
            throw new Exception("account changed");
    }
}
