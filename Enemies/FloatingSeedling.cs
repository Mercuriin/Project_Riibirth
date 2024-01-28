using Godot;
using System;

public partial class FloatingSeedling : Hurtable
{
    [Export] public float Speed = 0;
    [Export] public float JumpVelocity = -300.0f;
    [Export] public RayCast2D fallCheck;
    [Export] public RayCast2D playerCheck;
    [Export] public Vector2 direction = Vector2.Left;
    [Export] public float acceleration = 800.0f;
    [Export] public float speedFluctuationFrequency = 5.0f;
    [Export] public float behaviourChangeTime_Max = 3.0f;
    [Export] public float behaviourChangeTime_Min = 1.0f;
    [Export] public float respawnTime_max = 5f;
    float respawnTime_current;
    float behaviourChangeTime_current;
    Vector2 velocity;
    float targetSpeed;
    // Get the gravity from the project settings to be synced with RigidBody nodes.
    public float gravity = 0;
    Vector2 scale;
    int forward = -1;
    int forwardChange = -1;
    float time;
    Hurtbox hurtbox;
    AnimationNodeStateMachinePlayback stateMachine;
    RandomNumberGenerator rng;

    public override void _Ready()
    {
        base._Ready();
        stateMachine = (AnimationNodeStateMachinePlayback)GetNode<AnimationTree>("./AnimationTree").Get("parameters/playback");
        GetNode<AnimationTree>("./AnimationTree").Active = true;
        hurtbox = GetNode<Hurtbox>("Hurtbox");
        Spawn();
        targetSpeed = Speed;
        rng = new RandomNumberGenerator();
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        DecideBehaviour(delta);
        if (isDead)
            if (respawnTime_current > 0)
            {
                respawnTime_current -= (float)delta;
            }
            else
            {
                Spawn();
            }
    }

    public override void _PhysicsProcess(double delta)
    {
        Move((float)delta);
    }

    void Move(float delta)
    {
        velocity = Velocity;
        AdjustForwardDirection();
        // Add the gravity.
        if (!IsOnFloor())
            velocity.Y += gravity * (float)delta;

        if (IsOnFloor() && IsOnWall() && GetWallNormal().X != direction.X || (IsOnFloor() && !fallCheck.IsColliding()))
        {
            direction.X = -direction.X;
        }
        //float speedFluctuation = MathF.Sin(time += delta * speedFluctuationFrequency) / 2 + .5f;

        if (IsOnFloor())
            targetSpeed = Mathf.MoveToward(targetSpeed, Speed, delta * 800);
        else
            targetSpeed = Mathf.MoveToward(targetSpeed, Speed, delta * 200);

        if (direction != Vector2.Zero)
        {
            velocity.X = direction.X * targetSpeed;
        }
        else
        {
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
        }
        //velocity.X *= speedFluctuation;
        Velocity = velocity;
        MoveAndSlide();
    }
    void AdjustForwardDirection()
    {
        scale = Scale;
        if (direction.X < 0) forwardChange = -1;
        else if (direction.X > 0) forwardChange = 1;
        if (forward != forwardChange)
        {
            scale.X *= -1;
            forward = forwardChange;
        }
        Scale = scale;
    }

    public override HitResult HandleHit(int damage, Vector2 knockback, float knockback_Duration, bool heavy)
    {
        if (isDead) return HitResult.None;
        base.HandleHit(damage);

        //targetSpeed = direction.X * Mathf.Sign(knockback.X) * Mathf.Abs(knockback.X);

        //Velocity = new Vector2(Velocity.X, -knockback.Y);
        return HitResult.Hit_Light;
    }

    public override void HandleDeath()
    {
        base.HandleDeath();
        respawnTime_current = respawnTime_max;
    }

    public override void Despawn()
    {
        GD.Print("despawning");
        hurtbox.SetDisabled(true);
        //base.Despawn();
    }

    public override void Spawn()
    {
        GD.Print("spawning");
        hurtbox.SetDisabled(false);
        isDead = false;
        //base.Spawn();
    }

    public void OnPlayerInRange()
    {

    }

    public void Attack_Spikes()
    {

    }

    public void DecideBehaviour(double delta)
    {
        
    }

    public override void OnDeath()
    {
        base.OnDeath();
        Despawn();
    }
}
