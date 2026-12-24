using Godot;
using Godot.Collections;
using Plataforma2D;

public partial class Player : CharacterBody2D
{
    [Export]
    public int Health { get; set; } = 3;

    private const float Speed = 300.0f;
    private const float JumpVelocity = -400.0f;
    private const float Acceletion = 1500f;
    private const float Pricion = 2000f;
    
    private RemoteTransform2D _remoteTransform;
    private int _health;
    private EnumState _state = EnumState.IDLE;
    private AnimatedSprite2D _anim;

    private Dictionary<EnumState, string> _animationsMap = new()
    {
        [EnumState.IDLE] = "idle",
        [EnumState.JUMP] = "jump",
        [EnumState.RUN] = "run",
        [EnumState.DIE] = "die",
        [EnumState.HURT] = "hurt",
    };
    
    public override void _Ready()
    {
        _health = Health;
        _anim =  GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _remoteTransform = GetNodeOrNull<RemoteTransform2D>("RemoteTransform2D");
       
        
        var camera = GetTree().GetFirstNodeInGroup("main_camera");
        if (_remoteTransform is not null && camera is not null)
            _remoteTransform.RemotePath = camera.GetPath();
        
    }

    public override void _PhysicsProcess(double delta)
    {
        HandleInput(delta);
        PlayStateAnimations();
        MoveAndSlide();
    }
    public void HandleInput(double delta)
    {
        var velocity = Velocity;

        if (!IsOnFloor()) velocity += GetGravity() * (float)delta;
        

        if (Input.IsActionJustPressed("jump") && IsOnFloor()) velocity.Y = JumpVelocity;
        if (Input.IsActionJustReleased("jump") && velocity.Y < 0) velocity.Y *= 0.5f;

        float direction = Input.GetAxis("left", "right");
        
        if (direction != 0) velocity.X = Mathf.MoveToward(velocity.X, direction*Speed, Acceletion*(float)delta);
        
        else velocity.X = Mathf.MoveToward(velocity.X, 0, Pricion*(float)delta);
        
        Velocity = velocity;
        UpdateState(direction, velocity);
    }

    public void UpdateState(float direction, Vector2 velocity)
    {
        if(direction > 0) _anim.FlipH = false;
        else if(direction < 0) _anim.FlipH = true;
        
        if(!IsOnFloor()) _state = velocity.Y < 0 ? EnumState.JUMP :  EnumState.IDLE;
        else
        {
            if (direction != 0) _state = EnumState.RUN;
            else _state = EnumState.IDLE;
        }
    }

    public void PlayStateAnimations()=>
        _anim.Play(_animationsMap[_state]);


    public void OnHitBoxRegistered(Hurtbox area)
    {
        
        var velocity = Velocity;
        if(Velocity.Y > 0) velocity.Y = JumpVelocity;
        
        Velocity = velocity;
    }

    public void DamagedReceived(int amount, Vector2 knockback)
    {
        _health-=amount;
        if(knockback != Vector2.Zero) Velocity = knockback;
    }
}