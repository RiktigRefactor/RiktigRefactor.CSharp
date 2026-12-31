using System;
using System.Reflection;

class LabelAttribute : Attribute
{
    public int /*|*/Position { get; set; }
}

class TitleAttribute : LabelAttribute
{
    private int Order { get; set; }

    public int OrderOrDefault() => Order;
}

[Title(Position = 3)]
class Program
{
    static void Main()
    {
        if (typeof(Program).GetCustomAttribute<LabelAttribute>()!.Position != 3)
        {
            throw new Exception("The attribute sets the property of the base class.");
        }
    }
}
