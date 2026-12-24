using Godot;
using System;
using System.Threading.Tasks;
using Godot.Collections;
using Plataforma2D;

public partial class Shank : CharacterBody2D
{
    [ExportCategory("Enemy Properties")]
    [Export] 
    public float Speed { get; set; } = 100;
    [Export] 
    public int MaxHealth { get; set; } = 3;
    public int Direction { get; set; } = -1;

    private const float Friction = 1200f;

    private int _health;
    private EnumStateEnemy _stateEnemy = EnumStateEnemy.PATROL;
    
    private AnimatedSprite2D _anim;

    // O spritesheet do Opossum só tem a animação "default" por enquanto.
    private Dictionary<EnumStateEnemy, string> _animMap = new()
    {
        [EnumStateEnemy.PATROL] = "default",
        [EnumStateEnemy.HURT] = "default",
        [EnumStateEnemy.DIE] = "default"
    };

    public override void _Ready()
    {
        _health = MaxHealth;
        _anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
    }
    
    public override void _PhysicsProcess(double delta)
    {
        var velocity = Velocity;
        if (!IsOnFloor()) velocity += GetGravity() * (float)delta;

        if (_stateEnemy == EnumStateEnemy.PATROL)
        {
            velocity.X = Speed * Direction;

            if (Direction > 0) _anim.FlipH = true;
            else if (Direction < 0) _anim.FlipH = false;
        }
        else
        {
            velocity.X = Mathf.MoveToward(velocity.X, 0, Friction * (float)delta);
        }
        
        Velocity = velocity;
        
        MoveAndSlide();
    }

    public void OnTimerTimeout()
    {
        if (_stateEnemy == EnumStateEnemy.PATROL)
            Direction *= -1;
    }

    public async Task Die()
    {
        _ = ChangeState(EnumStateEnemy.DIE);
        var timer = GetTree().CreateTimer(0.5);
        await ToSignal(timer, SceneTreeTimer.SignalName.Timeout);
        QueueFree();
    }

    public void DamagedReceived(int amount, Vector2 knockback)
    {
        if (_stateEnemy == EnumStateEnemy.DIE) return;

        _health -= amount;
        Velocity = knockback;

        if (_health <= 0)
            _ = Die();
        else
            _ = ChangeState(EnumStateEnemy.HURT);
    }

    public async Task ChangeState(EnumStateEnemy state)
    {
        _stateEnemy = state;
        _anim.Play(_animMap[state]);
        
        if (state == EnumStateEnemy.HURT)
        {
            var timer = GetTree().CreateTimer(0.5);
            await ToSignal(timer, SceneTreeTimer.SignalName.Timeout);

            if (!IsInstanceValid(this) || _stateEnemy != EnumStateEnemy.HURT)
                return;

            _ = ChangeState(EnumStateEnemy.PATROL);
        }
    }
}
