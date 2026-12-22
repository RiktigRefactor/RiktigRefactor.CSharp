using System;

struct Transaction : IDisposable
{
    int _writes;

    public void Write() => _writes++;

    public void Dispose()
    {
        if (_writes != 1)
        {
            throw new Exception("The transaction should have one write, not " + _writes);
        }
    }
}

class Program
{
    static void Main()
    {
        using (var transaction = new Transaction())
        {
            /*[*/transaction.Write();/*]*/
        }
    }
}
