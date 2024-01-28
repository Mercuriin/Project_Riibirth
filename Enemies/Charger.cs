using Godot;
using System;

public partial class Charger : EnemyBase
{
    //[Export] public float Speed = 80.0f;
    //[Export] public float JumpVelocity = -300.0f;
    //[Export] public RayCast2D fallCheck;
    //[Export] public RayCast2D playerCheck;
    //[Export] public Vector2 direction = Vector2.Left;
    //[Export] public float acceleration = 800.0f;
    //[Export] public float speedFluctuationFrequency = 5.0f;
    //[Export] public float behaviourChangeTime_Max = 3.0f;
    //[Export] public float behaviourChangeTime_Min = 1.0f;
    float behaviourChangeTime_current;
    Vector2 velocity;
    float targetSpeed;
    // Get the gravity from the project settings to be synced with RigidBody nodes.
    //public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
    Vector2 scale;
    int forward = -1;
    int forwardChange = -1;
    float time;
    AnimationTree animationTree;
    AnimationNodeStateMachinePlayback stateMachine;
    RandomNumberGenerator rng;

    public override void _Ready()
    {
        base._Ready();
        animationTree = GetNode<AnimationTree>("./AnimationTree");
        stateMachine = (AnimationNodeStateMachinePlayback)GetNode<AnimationTree>("./AnimationTree").Get("parameters/playback");
        animationTree.Active = true;
        Spawn();
        gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
        targetSpeed = Speed;
        rng = new RandomNumberGenerator();
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        DecideBehaviour(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        Move((float)delta);
    }

    protected override void Move(float delta)
    {
        velocity = Velocity;
        AdjustForwardDirection();
        // Add the gravity.
        if (!IsOnFloor())
            velocity.Y += gravity * (float)delta;

        if (IsOnFloor() && IsOnWall() && GetWallNormal().X != direction.X || (IsOnFloor() && !groundCheck.IsColliding()))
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
    protected override void AdjustForwardDirection()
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

    protected override void OnPlayerInRange()
    {

    }

    public void Attack_Dash()
    {
        Speed = 80.0f;
        targetSpeed = Speed * 200;
        //Velocity = new Vector2(targetSpeed, 0);
    }


    public override void HitCallback()
    {
        animationTree.Advance(stateMachine.GetCurrentLength());
        Velocity = Vector2.Zero;
        Speed = 0;
        targetSpeed = 0;
        stateMachine.Travel("Idle");
    }

    protected override void DecideBehaviour(double delta)
    {
        if (playerCheck.IsColliding() && stateMachine.GetCurrentNode() != "Attack" && stateMachine.GetCurrentNode() != "Attack")
        {
            if (playerCheck.GetCollisionPoint().X - Position.X <= 32)
                stateMachine.Travel("Attack");
            else stateMachine.Travel("Attack");
        }
        behaviourChangeTime_current -= (float)delta;

        if (behaviourChangeTime_current <= 0)
        {
            behaviourChangeTime_current = rng.RandfRange(behaviourChangeTime_Min, behaviourChangeTime_Max);
            float behaviourDecisionRNG = rng.Randf();
            if (behaviourDecisionRNG < 0.5f)
            {
                stateMachine.Travel("Idle");
            }
            else
            {
                stateMachine.Travel("Move");
            }
        }
    }

    public override void OnDeath()
    {
        base.OnDeath();
        Despawn();
    }
}
