using Godot;
using System;

public partial class Item : Area2D
{
    private AnimatedSprite2D _anim;

    public override void _Ready()
    {
        _anim = GetNode<AnimatedSprite2D>("anim");
    }
    
    public void OnBodyEntered(Node2D body)=>
        _anim.Play("collect");

    public void AnimationFinished() => QueueFree();
}
