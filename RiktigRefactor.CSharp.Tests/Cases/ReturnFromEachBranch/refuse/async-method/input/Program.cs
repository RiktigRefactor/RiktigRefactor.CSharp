using System.Threading.Tasks;

class Program
{
    static async Task<int> Pick(bool flag)
    {
        await Task.Yield();
        int result;
        if (flag)
        {
            result = 1;
        }
        else
        {
            result = 2;
        }
        return /*|*/result;
    }

    static void Main()
    {
        if (Pick(true).Result != 1 || Pick(false).Result != 2)
        {
            throw new System.Exception("Expected 1 and 2.");
        }
    }
}
