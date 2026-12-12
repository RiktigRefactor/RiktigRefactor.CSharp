class Account
{
    int _balance;

    public Account(int opening)
    {
        Extracted(opening);
    }

    private void Extracted(int opening)
    {
        this._balance += opening;
        this._balance *= 2;
    }

    public int Balance => this._balance;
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
