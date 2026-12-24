interface ISized
{
    int Size();
}

class Box : ISized
{
    public int /*|*/Size() => 3;

    public int /*keep:|*/Count() => 3;
}

class Program
{
    static void Main()
    {
        ISized sized = new Box();
        if (sized.Size() != 3 || new Box().Size() != 3)
        {
            throw new System.Exception("wrong size");
        }
    }
}
