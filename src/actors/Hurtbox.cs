using Godot;
using System;

public partial class Hurtbox : Area2D
{

    [Signal]
    public delegate void DamagedReceivedEventHandler(int amount, Vector2 knockback);
    public void TakeDamege(int amount, Vector2 knockback)=> 
        EmitSignal(SignalName.DamagedReceived, amount, knockback);
}
