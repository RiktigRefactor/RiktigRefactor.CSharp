namespace UnityEngine
{
    class MonoBehaviour;
}

class Player : UnityEngine.MonoBehaviour
{
    public int /*|*/Glide() => 3;
}

class Program
{
    static void Main()
    {
        if (new Player().Glide() != 3)
        {
            throw new System.Exception("The result is not what it was.");
        }
    }
}
