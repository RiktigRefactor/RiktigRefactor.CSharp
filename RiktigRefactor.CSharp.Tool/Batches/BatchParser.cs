using System.Text.Json;

namespace RiktigRefactor.CSharp.Tool.Batches;

/// <summary>Reads the actions of a batch, each a request of the shared protocol whose <c>workspace</c> can be left out.</summary>
public static class BatchParser
{
    /// <summary>Reads JSON Lines, where blank lines are skipped.</summary>
    /// <param name="isExperimentalAllowed">Whether every action has the option <c>experimental</c>.</param>
    /// <exception cref="ArgumentException">A line is a mistake.</exception>
    public static IReadOnlyList<BatchAction> ParseLines(string text, string workspace, bool isExperimentalAllowed)
    {
        var actions = new List<BatchAction>();
        var number = 0;
        foreach (var line in text.Split('\n'))
        {
            number++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            try
            {
                using var document = JsonDocument.Parse(line);
                actions.Add(Parse(number, document.RootElement, workspace, isExperimentalAllowed));
            }
            catch (JsonException exception)
            {
                throw new ArgumentException($"Line {number} is not JSON: {exception.Message}", exception);
            }
            catch (ArgumentException exception)
            {
                throw new ArgumentException($"Line {number}: {exception.Message}", exception);
            }
        }

        return actions.Count > 0 ? actions : throw new ArgumentException("The batch has no actions.");
    }

    /// <exception cref="ArgumentException">The action is a mistake.</exception>
    public static BatchAction Parse(int line, JsonElement action, string workspace, bool isExperimentalAllowed)
    {
        var request = RequestParser.Parse(action, workspace);
        if (Path.GetFullPath(request.Workspace) != Path.GetFullPath(workspace))
        {
            throw new ArgumentException($"The workspace `{request.Workspace}` is not that of the batch, `{Path.GetFullPath(workspace)}`.");
        }

        var definition = RefactoringCatalog.Find(request.Refactoring)!;
        if (isExperimentalAllowed)
        {
            request = request with { Options = new Dictionary<string, object>(request.Options, StringComparer.Ordinal) { [RefactoringDefinition.Experimental] = true } };
        }

        RequestRunner.CheckRequiredOptions(definition.Options, request.Options);
        return new BatchAction(line, definition, request);
    }
}
