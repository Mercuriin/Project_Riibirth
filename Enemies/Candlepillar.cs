using Godot;
using System;

public partial class Candlepillar : Hurtable
{
    [Export] public float Speed = 80.0f;
    [Export] public float JumpVelocity = -400.0f;
    [Export] public RayCast2D fallCheck;
    [Export] public Vector2 direction = Vector2.Left;
    [Export] public float acceleration = 800.0f;
    Vector2 velocity;
    float targetSpeed;
    // Get the gravity from the project settings to be synced with RigidBody nodes.
    public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
    Vector2 scale;    
    int forward = -1;
    int forwardChange = -1;
    AnimationNodeStateMachinePlayback stateMachine;

    public override void _Ready()
    {
        base._Ready();
        stateMachine = (AnimationNodeStateMachinePlayback)GetNode<AnimationTree>("./AnimationTree").Get("parameters/playback");
        Spawn();
        targetSpeed = Speed;
    }
    public override void _PhysicsProcess(double delta)
	{
        Move((float) delta);
	}

	void Move(float delta)
	{
        velocity = Velocity;
        AdjustForwardDirection();
        // Add the gravity.
        if (!IsOnFloor())
            velocity.Y += gravity * (float)delta;

        if (IsOnWall() && GetWallNormal().X != direction.X || (IsOnFloor() && !fallCheck.IsColliding()))
        {
            direction.X = -direction.X;
        }

        if(IsOnFloor())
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

        targetSpeed = direction.X * Mathf.Sign(knockback.X) * Mathf.Abs(knockback.X);

        Velocity = new Vector2(Velocity.X, -knockback.Y);
        return HitResult.Hit_Light;
    }

    public override void OnDeath()
    {
        base.OnDeath();
        Despawn();
    }
}
