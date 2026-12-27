namespace RiktigRefactor.CSharp.Protocol;

public record FileRange(string File, Position Start, Position End)
{
    public bool Contains(FileRange other)
        => File == other.File && !IsBefore(other.Start, Start) && !IsBefore(End, other.End);

    static bool IsBefore(Position position, Position other) => (position.Line, position.Column).CompareTo((other.Line, other.Column)) < 0;
}
