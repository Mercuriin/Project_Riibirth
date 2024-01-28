using Godot;
using System;

public partial class Stingerfly_Hunter : Hurtable
{
    [Export] public float Speed = 80.0f;
    [Export] public float JumpVelocity = -300.0f;
    [Export] public RayCast2D fallCheck;
    [Export] public RayCast2D playerCheck;
    [Export] public ShapeCast2D AlertArea { get; set; }
    [Export] public Vector2 direction = Vector2.Left;
    [Export] public float acceleration = 800.0f;
    [Export] public float speedFluctuationFrequency = 5.0f;
    [Export] public float behaviourChangeTime_Max = 3.0f;
    [Export] public float behaviourChangeTime_Min = 1.0f;
    [Export] public Projectile projectile;
    [Export] public Node2D projectile_Spawnpoint;
    [Export] public Node2D Target { get; set; }
    [Export] public Vector2 TargetOffset { get; set; }
    [Export] public NavigationAgent2D NavigationAgent2D { get; set; }
    float behaviourChangeTime_current; 
    Vector2 velocity;
    float targetSpeed;
    // Get the gravity from the project settings to be synced with RigidBody nodes.
    public float gravity;
    Vector2 scale;
    int forward = -1;
    int forwardChange = -1;
    float time;
    AnimationNodeStateMachinePlayback stateMachine;
    RandomNumberGenerator rng;

    public override void _Ready()
    {
        base._Ready();
        gravity = 0;
        stateMachine = (AnimationNodeStateMachinePlayback)GetNode<AnimationTree>("./AnimationTree").Get("parameters/playback");
        GetNode<AnimationTree>("./AnimationTree").Active = true;
        projectile = GetNode<Projectile>("Projectile");
        Spawn();
        targetSpeed = Speed;
        rng = new RandomNumberGenerator();
        NavigationAgent2D = GetNode<NavigationAgent2D>("NavigationAgent2D");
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

    void Move(float delta)
    {
        velocity = Velocity;
        AdjustForwardDirection();
        // Add the gravity.        

        if (Target == null && IsOnWall() && GetWallNormal().X != direction.X || (IsOnFloor() && !fallCheck.IsColliding()))
        {
            direction.X = -direction.X;
        }        

        if (IsOnFloor())
            targetSpeed = Mathf.MoveToward(targetSpeed, Speed, delta * 800);
        else
            targetSpeed = Mathf.MoveToward(targetSpeed, Speed, delta * 200);

        if (NavigationAgent2D.IsNavigationFinished()) return;
        direction = Position.DirectionTo(NavigationAgent2D.GetNextPathPosition());
        GD.Print("Direction ", direction);
        if (direction != Vector2.Zero)
        {
            velocity.X = direction.X * targetSpeed;
            velocity.Y = direction.Y * targetSpeed;
        }
        else
        {
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
            velocity.Y = Mathf.MoveToward(Velocity.Y, 0, Speed);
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

        targetSpeed = direction.X * Mathf.Sign(knockback.X) * Mathf.Abs(knockback.X);

        Velocity = new Vector2(Velocity.X, -knockback.Y);
        return HitResult.Hit_Light;
    }

    public void OnPlayerInRange()
    {

    }

    public void FireProjectile()
    {
        projectile.Spawn(projectile_Spawnpoint.Position, Position.DirectionTo(Target.Position - new Vector2(0,32)));
    }
    public void Attack_Jump()
    {
        Speed = 80.0f;
        targetSpeed = Speed * 4;
        Velocity = new Vector2(targetSpeed, JumpVelocity);
    }

    public void Attack_Spikes()
    {

    }

    public void DecideBehaviour(double delta)
    {
        if(AlertArea.GetCollisionCount() > 0)
        Target = AlertArea.GetCollider(0) as Node2D;
        
        if (Target != null && stateMachine.GetCurrentNode() != "Attack")
        {
            GD.Print(Target.Name);
            if (playerCheck.GetCollisionPoint().X - Position.X <= 32)
                stateMachine.Travel("Attack");

                NavigationAgent2D.TargetPosition = Target.Position - new Vector2(TargetOffset.X * MathF.Sign(Target.Position.X -Position.X), TargetOffset.Y);                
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
