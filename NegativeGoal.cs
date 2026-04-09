// Negative goal: each time recorded, DEDUCTS points (for bad habit)
public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, int points) : base(name, description, -Math.Abs(points)) { }

    public override int RecordEvent()
    {
        // Lose points (negative value)
        return _points;
    }

    public override bool IsComplete() => false; // Never completes – continuous habit

    public override string GetDetailsString()
    {
        return $"[-] {_shortName} ({_description}) - Lose {Math.Abs(_points)} points each time";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal|{_shortName}|{_description}|{Math.Abs(_points)}";
    }
}