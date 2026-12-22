using System;

class Account
{
    public static bool /*|*/Matches(Account first, Account second) => true;
}

class Program
{
    static void Main()
    {
        dynamic first = new Account();
        dynamic second = new Account();
        if (first == second)
        {
            throw new Exception("Two accounts should not be the same reference.");
        }
    }
}
