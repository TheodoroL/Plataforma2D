using Godot;
using System;

public partial class Shank : CharacterBody2D
{
    [ExportCategory("Enemy Properties")]
    [Export] 
    public float Speed { get; set; } = 100;
    [Export] 
    public int Health { get; set; } = 1;
    public int Direction { get; set; } = -1;

    private AnimatedSprite2D _anim;

    public override void _Ready()
    {
        _anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
    }
    

    public override void _PhysicsProcess(double delta)
    {
        var velocity = Velocity;
        if(!IsOnFloor()) velocity += GetGravity() * (float) delta;

        velocity.X = Speed * Direction;

        if (Direction > 0) _anim.FlipH = true;
        else if (Direction < 0) _anim.FlipH = false;
        
        Velocity = velocity;
        
        MoveAndSlide();
    }

    public void OnTimerTimeout()
    {
        Direction *= -1;
    }
}
