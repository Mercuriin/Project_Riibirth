using Godot;
using System;
using System.ComponentModel.DataAnnotations;

public partial class BossEnemy_GiantSlime : Hurtable
{
    [Export] public float Speed = 300.0f;
    [Export] public float JumpVelocity = -600.0f;
    [Export] public PackedScene FragmentDroplet { get; set; }
    [Export] public float TriggerHealthValue_PhaseTwo { get; set; }
    [Export] public float TriggerHealthValue_PhaseThree { get; set; }
    Sprite2D Sprite2D { get; set; }
    [Export] public CharacterBody2D_Controller Player { get; set; }
    [Export(PropertyHint.Range, "0,1,")] public float Droplet_targetPlayerChance { get; set; }
    [Export] public float DropletSpawnInterval_default { get; set; }
    [Export] public int DropletAmount { get; set; }
    
    AnimationTree animator;
    AnimationNodeStateMachinePlayback stateMachine;

    public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
    public float moveInterval = 2f;
    public float moveInterval_current;
    float multiplier_jump = 1;
    float multiplier_move = 1;
    Vector2 velocity;

    Phase currentPhase = 0;
    Vector2 SpawnPosition { get; set; }
    Vector2 DropletSpawnPoint { get; set; }
    float DropletSpawnInterval { get; set; }
    float DropletSpawnInterval_current { get; set; }
    int DropletAmount_current { get; set; }
    RandomNumberGenerator RNG = new RandomNumberGenerator();
    CollisionShape2D CollisionShape { get; set; }

    public override void _Ready()
    {
        base._Ready();
        animator = GetNode<AnimationTree>("./Model/AnimationTree");
        stateMachine = (AnimationNodeStateMachinePlayback)animator.Get("parameters/playback");
        Sprite2D = GetNode<Sprite2D>("./Model/Sprite2D");
        CollisionShape = GetNode<CollisionShape2D>("CollisionShape2D");
        DropletSpawnPoint = GetNode<Node2D>("DropletSpawnPoint").GlobalPosition;
        DropletAmount_current = DropletAmount;
        SpawnPosition = GlobalPosition;
        SetProcess(false);
        SetPhysicsProcess(false);
        Sprite2D.Hide();
        CollisionShape.SetDeferred("disabled", true);
    }
    public override void _PhysicsProcess(double delta)
	{
        GD.Print(currentPhase);
        switch (currentPhase)
        {
            case Phase.One:
                Routine_PhaseOne((float)delta);
                break;
            case Phase.Two:
                Routine_PhaseTwo((float)delta);
                break;
            case Phase.Three:
                Routine_PhaseThree((float)delta);
                break;
            case Phase.Ceiling:
                Routine_PhaseCeiling((float)delta);
                break;
            default:
                break;

        }
    }

    public void Routine_PhaseOne(float delta)
    {
        velocity = Velocity;

        // Add the gravity.
        if (IsOnFloor())
        {
            if (moveInterval_current <= 0)
            {
                
                stateMachine.Travel("GiantSlime_Jump");                
                
                moveInterval_current = moveInterval;
                GD.Print("Try Jump");
            }
            GD.Print("Grounded");
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Mathf.Abs(Speed));
        }
        else
        {
            velocity.Y += gravity * (float)delta;
            velocity.X = Speed * multiplier_move;
        }
        if (IsOnWallOnly() && GetWallNormal().X != Mathf.Sign(Speed))
        {
            Speed = -Speed;
        }
        moveInterval_current -= (float)delta;
        if (health_current < TriggerHealthValue_PhaseTwo)
        {
            JumpVelocity = -1000f;
            if (IsOnCeiling())
            {
                currentPhase = Phase.Ceiling;
                return;
            }
        }
        Velocity = velocity;
        MoveAndSlide();
    }

    public void Routine_PhaseCeiling(float delta)
    {
        if (IsOnCeiling())
        {
            gravity = 0;
            Velocity = Vector2.Zero;
            velocity = Velocity;
            Sprite2D.FlipV = true;
            Sprite2D.Hide();
        }
        DropletSpawnInterval_current -= delta;

        if (DropletSpawnInterval_current <= 0)
        {
            DropletSpawnInterval = .55f-Mathf.Sin((DropletAmount - DropletAmount_current) / (float)DropletAmount * Mathf.Pi) * .5f;
            GD.Print(DropletSpawnInterval);
            SpawnDroplet();
            DropletSpawnInterval_current = DropletSpawnInterval;
        }
        if(DropletAmount_current <= 0)
        {
            if (health_current <= TriggerHealthValue_PhaseThree)
            {
                gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
                currentPhase = Phase.Three;
                Sprite2D.FlipV = false;
                Sprite2D.Show();
                DropletAmount_current = DropletAmount;
                Position = SpawnPosition;
                stateMachine.Travel("GiantSlime_Spawn");
                JumpVelocity = -600f;
                moveInterval = moveInterval * .5f;
            }
            else if (health_current <= TriggerHealthValue_PhaseTwo)
            {
                gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
                currentPhase = Phase.Two;
                Sprite2D.FlipV = false;
                Sprite2D.Show();
                Position = SpawnPosition;
                DropletAmount_current = DropletAmount;
                stateMachine.Travel("GiantSlime_Spawn");
                JumpVelocity = -600f;
            }            
        }
    }

    public void Routine_PhaseTwo(float delta)
    {
        velocity = Velocity;

        // Add the gravity.
        if (IsOnFloor())
        {
            if (moveInterval_current <= 0)
            {
                bool attackChance = RNG.Randf() <= .2f;
                if (attackChance)
                {
                    Attack();
                }
                else
                {
                    stateMachine.Travel("GiantSlime_Jump");
                }
                moveInterval_current = moveInterval;
            }
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Mathf.Abs(Speed));
        }
        else
        {
            velocity.Y += gravity * (float)delta;
            velocity.X = Speed * multiplier_move;
        }
        if (IsOnWallOnly() && GetWallNormal().X != Mathf.Sign(Speed))
        {
            Speed = -Speed;
        }
        moveInterval_current -= (float)delta;
        if (health_current < TriggerHealthValue_PhaseThree)
        {
            JumpVelocity = -1000f;
            if (IsOnCeiling())
            {
                currentPhase = Phase.Ceiling;
                return;
            }
        }
        Velocity = velocity;
        MoveAndSlide();
        Velocity = velocity;
        MoveAndSlide();
    }
    public void Routine_PhaseThree(float delta)
    {
        velocity = Velocity;
        
        // Add the gravity.
        if (IsOnFloor())
        {
            if (moveInterval_current <= 0)
            {
                bool attackChance = RNG.Randf() <= .4f;
                if (attackChance)
                {
                    Attack();
                }
                else
                {
                    stateMachine.Travel("GiantSlime_Jump");
                }
                moveInterval_current = moveInterval;
            }
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Mathf.Abs(Speed));
        }
        else
        {
            velocity.Y += gravity * (float)delta;
            velocity.X = Speed * multiplier_move;
        }
        if (IsOnWallOnly() && GetWallNormal().X != Mathf.Sign(Speed))
        {
            Speed = -Speed;
        }
        moveInterval_current -= (float)delta;
        Velocity = velocity;
        MoveAndSlide();
    }

    void SpawnDroplet()
    {
        float spawnVarianceX = RNG.RandiRange(-500, 500);
        bool spawnOnPlayer = RNG.Randf() < Droplet_targetPlayerChance;
        GiantSlime_FragmentDroplet fragment = FragmentDroplet.Instantiate() as GiantSlime_FragmentDroplet;
        GetTree().CurrentScene.AddChild(fragment);
        fragment.Position = spawnOnPlayer
            ? new Vector2(Player.GlobalPosition.X, DropletSpawnPoint.Y)
            : new Vector2(DropletSpawnPoint.X + spawnVarianceX, DropletSpawnPoint.Y);

        DropletAmount_current--;
    }

    public void Jump()
    {
        multiplier_jump = RNG.RandfRange(.75f, 1.25f);
        multiplier_move = RNG.RandfRange(.5f, 1.5f);
        Velocity = new Vector2(Velocity.X, JumpVelocity * multiplier_jump);
    }

    public override void Spawn()
    {
        base.Spawn();
        stateMachine.Travel("GiantSlime_Spawn");
        SetProcess(true);
        SetPhysicsProcess(true);
        CollisionShape.SetDeferred("disabled", false);
        Sprite2D.Show();
    }
    public void Attack()
    {
        stateMachine.Travel("GiantSlime_Spikes");
    }
    enum Phase
    {
        One,
        Two,
        Three,
        Ceiling
    }
}

