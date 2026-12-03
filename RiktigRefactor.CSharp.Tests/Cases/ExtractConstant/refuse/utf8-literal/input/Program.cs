class Program
{
    static System.ReadOnlySpan<byte> Bytes() => /*[*/"abc"u8/*]*/;

    static void Main()
    {
        if (Bytes().Length != 3)
        {
            throw new System.Exception("Bytes should have 3 bytes.");
        }
    }
}
