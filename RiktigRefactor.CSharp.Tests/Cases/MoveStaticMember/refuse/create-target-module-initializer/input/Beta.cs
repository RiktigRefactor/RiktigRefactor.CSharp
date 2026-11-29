using System.Runtime.CompilerServices;
internal static class Beta
{
    [ModuleInitializer]
    internal static void Second() => Log.Text += "B";
}
