using System.Text.Json.Nodes;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool.Batches;

/// <param name="Combined">The success with the edits of all applied actions, or a refusal when nothing is applied.</param>
/// <param name="Actions">One result for each action, in the order of the input.</param>
/// <param name="Commit">The message for the combined edits, or null when nothing is applied or none was asked for.</param>
public record BatchResult(RefactoringResult Combined, IReadOnlyList<ActionResult> Actions, CommitMessage? Commit)
{
    public bool IsRefused => Combined.Status == RefactoringStatus.Refused;

    public bool IsPartial => !IsRefused && Actions.Any(action => action.Result.Status == RefactoringStatus.Refused);

    /// <summary>The result as JSON, with paths relative to the workspace's directory.</summary>
    public string ToJson(string workspaceRoot)
    {
        JsonObject Json(RefactoringResult result) => (JsonObject)JsonNode.Parse(RefactoringCommand.ToJson(result.WithWorkspaceRelativePaths(workspaceRoot)))!;
        var combined = Json(Combined);
        var results = Actions.Select(action =>
        {
            var json = new JsonObject { ["line"] = action.Action.Line, ["refactoring"] = action.Action.Definition.Name };
            foreach (var (name, value) in Json(action.Result).Where(member => member.Key != "workspaceRoot"))
            {
                json[name] = value?.DeepClone();
            }

            if (action.ConflictsWith.Count > 0)
            {
                json["conflictsWith"] = new JsonArray([.. action.ConflictsWith.Select(line => (JsonNode)line)]);
            }

            return (JsonNode)json;
        });
        var batch = new JsonObject
        {
            ["status"] = IsPartial ? "partial" : IsRefused ? "refused" : "success",
            ["workspaceRoot"] = combined["workspaceRoot"]?.DeepClone(),
            ["edits"] = combined["edits"]?.DeepClone(),
            ["warnings"] = combined["warnings"]?.DeepClone(),
            ["results"] = new JsonArray([.. results]),
        };
        if (Commit is not null)
        {
            batch["commit"] = new JsonObject { ["subject"] = Commit.Subject, ["body"] = Commit.Body, ["trailer"] = Commit.Trailer };
        }

        return batch.ToJsonString(RefactoringCommand.JsonOptions);
    }
}
