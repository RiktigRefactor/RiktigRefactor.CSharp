using System.Runtime.CompilerServices;

class Player
{
    int /*|*/Glide() => 3;

    public int Move() => this.Glide();
}

static class Accessors
{
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "Glide")]
    public static extern int CallGlide(Player player);
}

class Program
{
    static void Main()
    {
        if (Accessors.CallGlide(new Player()) != 3 || new Player().Move() != 3)
        {
            throw new System.Exception("The result is not what it was.");
        }
    }
}
