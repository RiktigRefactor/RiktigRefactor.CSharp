class Program
{
    static string Caller([System.Runtime.CompilerServices.CallerMemberName] string name = "") => name;

    static string Own() => Caller();

    static void Main()
    {
        var name = /*|*/Own();
        if (name != "Own")
        {
            throw new System.Exception("The caller is Own.");
        }
    }
}
