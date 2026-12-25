namespace UnityEngine
{
    class MonoBehaviour;
}

class Player : UnityEngine.MonoBehaviour
{
    public static int Glide(Player player) => 3;
}

class Program
{
    static void Main()
    {
        if (Player.Glide(new Player()) != 3)
        {
            throw new System.Exception("The result is not what it was.");
        }
    }
}
