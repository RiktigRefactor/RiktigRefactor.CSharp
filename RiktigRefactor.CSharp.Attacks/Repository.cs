namespace RiktigRefactor.CSharp.Attacks;

public static class Repository
{
    /// <returns>The directory of this repo, which the current directory is in.</returns>
    public static string Find()
    {
        for (var directory = new DirectoryInfo(Directory.GetCurrentDirectory()); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "RiktigRefactor.CSharp.slnx")))
            {
                return directory.FullName;
            }
        }

        throw new InvalidOperationException("Run this in the RiktigRefactor.CSharp repo.");
    }
}
