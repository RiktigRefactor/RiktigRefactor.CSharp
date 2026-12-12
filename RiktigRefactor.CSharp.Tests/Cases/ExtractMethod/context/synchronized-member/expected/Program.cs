using System.Runtime.CompilerServices;
using System.Threading;

class Counter
{
    int _count;

    [MethodImpl(MethodImplOptions.Synchronized)]
    public bool IsLockedWhileCounting()
    {
        bool isLocked = Extracted();
        return isLocked;
    }

    private bool Extracted()
    {
        this._count++;
        var isLocked = Monitor.IsEntered(this);
        return isLocked;
    }
}

class Program
{
    static void Main()
    {
        if (!new Counter().IsLockedWhileCounting())
        {
            throw new System.Exception("The counter should be locked while it counts.");
        }
    }
}
