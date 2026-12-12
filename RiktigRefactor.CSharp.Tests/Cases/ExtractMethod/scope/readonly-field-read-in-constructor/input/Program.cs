class Account
{
    readonly int _balance;

    public Account(int opening)
    {
        this._balance = opening;
        /*[*/var twice = this._balance * 2;/*]*/
        this.Twice = twice;
    }

    public int Twice { get; }
}

class Program
{
    static void Main()
    {
        if (new Account(4).Twice != 8)
        {
            throw new System.Exception("Twice should be 8.");
        }
    }
}
