using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task<int> Load(int id)
    {
        await Task.Yield();
        return id * 10;
    }

    static async Task<int> Run(int id)
    {
        if (id > 5)
        {
            return await ((Func<int, Task<int>>)(static async (id) =>
            {
                var loaded = await Load(id);
                if (loaded > 100)
                {
                    return 100;
                }

                return loaded;
            }))(id);
        }

        return id;
    }

    static void Main()
    {
        Check(Run(6).GetAwaiter().GetResult(), 60);
        Check(Run(20).GetAwaiter().GetResult(), 100);
        Check(Run(2).GetAwaiter().GetResult(), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
