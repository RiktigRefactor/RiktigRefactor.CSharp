using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential)]
struct Point
{
    public int X;
    public int /*|*/Y;
}

class Program
{
    static void Main()
    {
        if (Marshal.OffsetOf<Point>("Y") != 4)
        {
            throw new System.Exception("The runtime finds the field by its name.");
        }
    }
}
