namespace RiktigRefactor.CSharp.Tool.Batches;

/// <param name="Line">The line of the action in the input, from 1.</param>
public record BatchAction(int Line, RefactoringDefinition Definition, RefactoringRequest Request)
{
    public bool IsRename => Definition.Name == "rename";
}
