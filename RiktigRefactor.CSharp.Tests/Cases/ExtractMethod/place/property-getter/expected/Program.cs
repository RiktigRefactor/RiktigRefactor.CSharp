class Circle
{
    double _radius = 2;

    public double Area
    {
        get
        {
            var radius = this._radius;
            return Extracted(radius);
        }
    }

    private static double Extracted(double radius) => radius * radius * 3;

    public double Radius => this._radius;
}

class Program
{
    static void Main()
    {
        if (new Circle().Area != 12)
        {
            throw new System.Exception("The area should be 12.");
        }
    }
}
