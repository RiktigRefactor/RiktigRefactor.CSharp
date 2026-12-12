#nullable enable
class Program
{
    static string? Describe(string? name, int? age)
    {
        string? text = Extracted(name, age);
        return text;
    }

    private static string? Extracted(string? name, int? age)
    {
        string? text = name is null ? null : name + age;
        return text;
    }

    static void Main()
    {
        if (Describe("a", 1) != "a1" || Describe(null, 1) != null)
        {
            throw new System.Exception("The description is wrong.");
        }
    }
}
