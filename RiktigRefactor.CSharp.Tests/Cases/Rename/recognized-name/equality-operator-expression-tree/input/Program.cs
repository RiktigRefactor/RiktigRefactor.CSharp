using System;
using System.Linq.Expressions;

class Account
{
    public static bool /*|*/op_Equality(Account first, Account second) => true;
}

class Program
{
    static void Main()
    {
        Expression<Func<Account, Account, bool>> same = (first, second) => first == second;
        if (!same.Compile()(new Account(), new Account()))
        {
            throw new Exception("The expression tree should call op_Equality.");
        }
    }
}
