interface ISized
{
    int Size();
}

class Box
{
    public int /*|*/Size() => 3;

    public int /*keep:|*/Count() => 3;
}

class Crate : Box, ISized
{
}

class Program
{
    static void Main()
    {
        ISized sized = new Crate();
        if (sized.Size() != 3 || new Box().Size() != 3)
        {
            throw new System.Exception("wrong size");
        }
    }
}
