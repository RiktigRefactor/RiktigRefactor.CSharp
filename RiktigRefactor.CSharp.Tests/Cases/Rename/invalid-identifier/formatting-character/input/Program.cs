using System;

ref struct Guard : IDisposable
{
    public void /*|*/Release() => Console.WriteLine("released");

    void IDisposable.Dispose() => Console.WriteLine("disposed");
}

class Program
{
    static void Main()
    {
        using (new Guard())
        {
        }
    }
}
