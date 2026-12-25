namespace UnityEngine
{
    class MonoBehaviour;
}

class Player : UnityEngine.MonoBehaviour
{
    public int Steps = 3;

    public int Glide() => this.Steps;
}

class Program
{

    static void Main()
    {
        Check(new Player().Glide(), 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
