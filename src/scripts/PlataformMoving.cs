using System.Threading.Tasks;
using Godot;

[Tool]
public partial class PlataformMoving : AnimatableBody2D
{
    [Export] public float Speed { get; set; } = 80f;
    [Export] public float Distance { get; set; } = 128f;
    [Export] public Vector2 Direction { get; set; } = Vector2.Right;
    [Export] public float WaitTime { get; set; } = 0f;
    [Export] public bool Loop { get; set; } = true;

    private Vector2 _origin;
    private Vector2 _destination;
    private bool _forward = true;
    private bool _waiting = false;

    public override void _Ready()
    {
        _origin = GlobalPosition;
        var dir = Direction.LengthSquared() > 0.0001f ? Direction.Normalized() : Vector2.Right;
        _destination = _origin + dir * Distance;
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        if (Engine.IsEditorHint())
            QueueRedraw();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_waiting || Engine.IsEditorHint())
            return;

        var target = _forward ? _destination : _origin;
        GlobalPosition = GlobalPosition.MoveToward(target, Speed * (float)delta);

        if (GlobalPosition.DistanceTo(target) < 0.01f && Loop)
        {
            GlobalPosition = target;
            _forward = !_forward;

            if (WaitTime > 0f)
                _ = Wait();
        }
    }

    public async Task Wait()
    {
        _waiting = true;

        var timer = GetTree().CreateTimer(WaitTime);
        await ToSignal(timer, SceneTreeTimer.SignalName.Timeout);

        if (!IsInstanceValid(this))
            return;

        _waiting = false;
    }

    public override void _Draw()
    {
        if (!Engine.IsEditorHint())
            return;

        var dir = Direction.LengthSquared() > 0.0001f ? Direction.Normalized() : Vector2.Right;
        var target = dir * Distance;
        var red = new Color(1.0f, 0.3f, 0.3f, 0.9f);

        DrawDashedLine(Vector2.Zero, target, new Color(1.0f, 0.3f, 0.3f, 0.8f), 2f, 6f);
        DrawCircle(Vector2.Zero, 5f, new Color(0.3f, 0.8f, 1.0f, 0.9f));
        DrawCircle(target, 7f, red);

        float crossSize = 10f;
        DrawLine(target + new Vector2(-crossSize, 0), target + new Vector2(crossSize, 0), red, 2f);
        DrawLine(target + new Vector2(0, -crossSize), target + new Vector2(0, crossSize), red, 2f);
    }
}