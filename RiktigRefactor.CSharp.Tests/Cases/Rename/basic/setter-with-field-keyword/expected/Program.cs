using System;

class Account
{
    public int Balance { get; set => field = value; }

    public static string Title() => "account";
}

class Program
{
    static void Main()
    {
        Console.WriteLine(Account.Title() + new Account { Balance = 3 }.Balance);
        if (Account.Title() != "account" || new Account { Balance = 3 }.Balance != 3)
            throw new Exception("account changed");
    }
}
