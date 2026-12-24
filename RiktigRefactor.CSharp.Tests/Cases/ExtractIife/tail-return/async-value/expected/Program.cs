using System;
using System.Threading.Tasks;

class Program
{
    static async Task<long> LoadAsync(int number)
    {
        await Task.Yield();
        return ((Func<int, long>)(static (number) =>
        {
            if (number < 0)
            {
                throw new ArgumentException("negative");
            }

            return number;
        }))(number);
    }

    static void Main()
    {
        var failed = LoadAsync(-1);
        var isStoredInTask = failed.ContinueWith(task => task.Exception?.InnerException is ArgumentException).GetAwaiter().GetResult();
        if (!isStoredInTask || LoadAsync(4).GetAwaiter().GetResult() != 4L)
        {
            throw new Exception("The task should hold the value or the exception.");
        }
    }
}
