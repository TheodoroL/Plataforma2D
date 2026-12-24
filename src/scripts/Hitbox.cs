using Godot;
using System;

public partial class Hitbox : Area2D
{
    [Signal] 
    public delegate void HitRegisteredEventHandler(Hurtbox hitbox);

    [Export] public int Damage { get; set; } = 1;
    [Export] public float KnockbackForce { get; set; } = 500;
    [Export] public float KnockbackUpward { get; set; } = 200;

    public void OnAreEntered(Hurtbox area)
    {
            var direction =  Mathf.Sign(area.GlobalPosition.X - GlobalPosition.X);
            
            if(direction == 0) direction = 1;
            
            var finalKnockBack = new Vector2(direction * KnockbackForce, -KnockbackUpward);
            
            area.TakeDamege(Damage,  finalKnockBack);
            EmitSignal(SignalName.HitRegistered, area);
    } 
}
