using System;
using System.Reflection;

class LabelAttribute : Attribute
{
    public int Order { get; set; }
}

class TitleAttribute : LabelAttribute
{
    private int /*|*/Rank { get; set; }

    public int RankOrDefault() => Rank;
}

[Title(Order = 3)]
class Program
{
    static void Main()
    {
        if (typeof(Program).GetCustomAttribute<LabelAttribute>()!.Order != 3)
        {
            throw new Exception("The attribute sets the property of the base class.");
        }
    }
}
