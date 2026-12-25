namespace UnityEngine
{
    class MonoBehaviour;
}

class Player : UnityEngine.MonoBehaviour
{
    public int Steps = 3;
}

class Program
{
    public static int /*|*/Glide(Player player) => player.Steps;

    static void Main()
    {
        Check(Glide(new Player()), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
