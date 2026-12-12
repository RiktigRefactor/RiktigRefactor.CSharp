static class Scaling
{
    public static int Scale(this int value) => value * 10;
}

partial class Calculator
{
    public static int Ten() => 1.Scale();
}
