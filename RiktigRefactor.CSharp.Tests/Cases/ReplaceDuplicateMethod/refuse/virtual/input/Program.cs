class Shape
{
    public virtual int /*keep:|*/Sides() => 0;

    public int /*|*/Corners() => 0;
}

class Program
{
    static void Main()
    {
        if (new Shape().Corners() != 0)
        {
            throw new System.Exception("wrong corners");
        }
    }
}
