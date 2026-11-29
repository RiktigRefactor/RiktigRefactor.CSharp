public interface INamed
{
    static virtual string Name() => "default";

    static string Via<T>()
        where T : INamed
        => T.Name();
}

public struct Pricing : INamed
{
}
