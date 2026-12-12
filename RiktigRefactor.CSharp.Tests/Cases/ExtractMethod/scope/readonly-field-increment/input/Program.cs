class Account
{
    readonly int _balance;

    public Account(int opening)
    {
        /*[*/_balance++;
        _balance += opening;/*]*/
    }

    public int Balance => _balance;
}

class Program
{
    static void Main()
    {
        if (new Account(4).Balance != 5)
        {
            throw new System.Exception("The balance should be 5.");
        }
    }
}
