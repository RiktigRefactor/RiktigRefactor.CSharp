using System.Runtime.CompilerServices;

[System.AttributeUsage(System.AttributeTargets.Method)]
public class TagAttribute([CallerFilePath] string path = "") : System.Attribute
{
    public string Path { get; } = path;
}
