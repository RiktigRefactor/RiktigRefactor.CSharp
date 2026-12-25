namespace UnityEngine
{
    public class MonoBehaviour
    {
    }
}

class Player : UnityEngine.MonoBehaviour
{
    public int Twice(int value)
    {
        return Helper(value);
    }

    private static int Helper(int value) => value * 2;
}

class Program
{
    static void Main()
    {
        if (new Player().Twice(4) != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
