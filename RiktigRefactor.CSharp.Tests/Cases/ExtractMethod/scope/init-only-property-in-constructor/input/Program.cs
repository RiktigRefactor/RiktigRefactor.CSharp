class Account
{
    public Account(int opening)
    {
        /*[*/this.Balance = opening * 2;/*]*/
    }

    public int Balance { get; init; }
}

class Program
{
    static void Main()
    {
        if (new Account(4).Balance != 8)
        {
            throw new System.Exception("The balance should be 8.");
        }
    }
}
