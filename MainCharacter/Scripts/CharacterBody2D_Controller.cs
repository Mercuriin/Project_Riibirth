using Godot;
using Godot.Collections;
using MEC;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using static Godot.TextServer;

public partial class CharacterBody2D_Controller : Hurtable
{
    [Export] public float Speed = 160.0f;
    private float _targetSpeed = 160.0f;

    public float TargetSpeed
    {
        get => _targetSpeed;
        set
        {
            _targetSpeed = value;
        }
    }
    [Export] public int max_jumps;
    [Export] public float JumpVelocity = -400.0f;
    [Export] public float DodgeVelocity = 500.0f;
    [Export] public float WallJumpVelocity = 400.0f;
    [Export] public float WallClimbJumpVelocity = 160.0f;
    [Export] public float MinJumpVelocity = -200.0f;
    [Export] public Vector2 InputDirection { get; set; }

    [Export] public float CoyoteTimeGround_current = .1f;
    [Export] public float CoyoteTimeWall_current = .1f;
    [Export] public float CoyoteTime_max = .1f;

    [Export] public float WallStickTime_Max = 3f;
    [Export] public float WallStickTime_Current = 3f;
    [Export] public float WallUnstickTime_Max = .1f;
    [Export] public float WallUnstickTime_Current = .1f;
    [Export] public float WallStickCooldown_Max = .1f;
    [Export] public float WallStickCooldown_Current = .1f;
    [Export] public float WallSlideTime = 2f;
    [Export] public float WallSlideSpeed = 80f;

    [Export] public bool attacking;
    [Export] public bool recovering;
    [Export] public bool isParrying;
    [Export] public bool isIFraming;

    [Export] public float acceleration_grounded = 15f;
    [Export] public float acceleration_airial = 5f;
    [Export] public float deceleration_grounded = 1200.0f;
    [Export] public float deceleration_airial = 200.0f;
    [Export] public ShapeCast2D ClimbBox;
    [Export] public RayCast2D GroundRay;
    [Export] public RayCast2D RoofRay;

    Vector2 velocity;
    Vector2 scale;
    // Get the gravity from the project settings to be synced with RigidBody nodes.
    public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();

    public WeaponSystem weaponSystem;
    AnimationTree animator;
    CollisionShape2D collider;
    AnimationNodeStateMachinePlayback stateMachine;
    Sprite2D spriteRenderer;

    public int forward = 1;
    int forwardChange = 1;
    bool lockDirection;
    bool inKnockback;
    bool positionFrozen;
    public bool Jump_start { get; set; }
    public bool Jump_cancel { get; set; }
    int jumps_left;
    bool fall;
    bool grounded;
    public bool canFootstool;
    string lastAttack;
    int attackString_counter = 0;
    int attackString_count = 2;

    RayCast2D[] ClimbRays = new RayCast2D[5];

    public delegate void forwardChangedDelegate();
    public forwardChangedDelegate forwardChangeEvent;
    public override void _Ready()
    {
        base._Ready();
        weaponSystem = GetNode<WeaponSystem>("./WeaponSystem");
        animator = GetNode<AnimationTree>("./AnimationTree");
        stateMachine = (AnimationNodeStateMachinePlayback)animator.Get("parameters/playback");
        collider = GetNode<CollisionShape2D>("./CollisionShape2D");
        animator.Active = true;

        jumps_left = max_jumps;

        int i = 0;
        foreach (RayCast2D ray in collider.GetChildren())
        {
            ClimbRays[i] = ray;
            i++;
        }
        AddToGroup("player");
    }
    public override void _Process(double delta)
    {
        if (positionFrozen) return;
        base._Process(delta);
        AdjustDirection();
        animator.Set("parameters/Riin_Move/blend_position", Mathf.Abs(Velocity.X));
        ScanForLedge();
        if (Input.IsActionJustPressed("dodge"))
        {
            Dodge();
        }
    }
    public override void _PhysicsProcess(double delta)
    {
        if (positionFrozen) return;
        //if (lockDirection) GD.Print("knockback : " + Velocity);
        velocity = Velocity;
        // Add the gravity.

        HandleCoyoteTime((float)delta);

        if (IsLedgeClimbing())
        {
            velocity.X = 0;
        }
        else
        {
            TargetSpeed = Mathf.MoveToward(
                TargetSpeed,
                Speed,
                (float)delta * 4000
            );
            if (InputDirection != Vector2.Zero)
            {
                float targetvelocityX = InputDirection.X * TargetSpeed;
                velocity.X = IsOnFloor()
                    ? Mathf.Lerp(velocity.X, targetvelocityX, (float)delta * acceleration_grounded)
                    : Mathf.Lerp(velocity.X, targetvelocityX, (float)delta * acceleration_airial);
            }
            else
            {
                velocity.X = Mathf.MoveToward(Velocity.X, 0, deceleration_grounded * (float)delta);
            }
        }
        if (!IsOnFloor())
        {
            velocity.Y += gravity * (float)delta;

            if (HandleWall() == LedgeInteraction.Stick) HandleWallStick((float)delta);
        }
        else
        {
            jumps_left = max_jumps;
        }
        if (Jump_start) HandleJump();
        if (Jump_cancel) CancelJump();

        Velocity = velocity;

        MoveAndSlide();
    }

    void OnAnimationFinished(StringName animation)
    {
        if (animation == "Riin_LedgeStep" || animation == "Riin_LedgeClimb_Full" || animation == "Riin_LedgeClimb_Hip")
        {

        }
    }

    void OnAnimationStarted(StringName animation)
    {
        string animName = animation.ToString();
        animName = animName.Remove(animName.Length - 3);
        if (animName.Split("_").Length == 4 && animName.Split("_")[3] == "Forward")
        {
            GD.Print("Forward Attack - Increase AttackString");
        }
        if (animName.StartsWith("Riin"))
        {
            GD.Print(animName);
        }
    }

    #region Movement Base
    void AdjustDirection()
    {
        if (lockDirection) return;
        scale = Scale;
        if (velocity.X < 0) forwardChange = -1;
        else if (velocity.X > 0) forwardChange = 1;
        if (forward != forwardChange)
        {
            scale.X *= -1;
            forward = forwardChange;
            forwardChangeEvent();
        }
        Scale = scale;
    }

    void HandleCoyoteTime(double delta)
    {
        if (!IsOnFloor())
        {
            CoyoteTimeGround_current -= (float)delta;
        }
        else
        {
            CoyoteTimeGround_current = CoyoteTime_max;
        }
        if (!IsOnWallOnly())
        {
            CoyoteTimeWall_current -= (float)delta;
        }
        else
        {
            CoyoteTimeWall_current = CoyoteTime_max;
        }
    }

    public void HandleJump()
    {
        if (IsOnFloor() || CoyoteTimeGround_current > 0)
        {
            Jump();
        }
        else if (canFootstool)
        {
            FootStool();
            canFootstool = false;
        }
        else if (IsOnWallOnly() || CoyoteTimeWall_current > 0)
        {
            velocity.X = (InputDirection.X == GetWallNormal().X ? WallJumpVelocity : WallClimbJumpVelocity) * GetWallNormal().X;
            Jump();
        }
        else if (jumps_left > 0)
        {
            jumps_left--;
            Jump();
        }
        Jump_start = false;
    }

    void Dodge()
    {
        TargetSpeed = DodgeVelocity;
        stateMachine.Start("Riin_DodgeRoll");
    }

    public void Jump_alt()
    {
        velocity.Y = JumpVelocity;
    }
    public void Jump()
    {
        velocity.Y = JumpVelocity;
        if (stateMachine.GetCurrentNode() == "Riin_Jump_Land" || velocity.X != 0)
        {
            animator.Advance(stateMachine.GetCurrentLength());
            stateMachine.Start("Riin_Jump_Rise");
        }
        else if (IsLedgeClimbing())
        {
            animator.Advance(stateMachine.GetCurrentLength());
            stateMachine.Start("Riin_Jump_Rise");
            TargetSpeed = Speed;
        }
        else
        {
            stateMachine.Travel("Riin_Jump_Rise");
        }
    }

    void FootStool()
    {
        velocity.Y = JumpVelocity;
        animator.Advance(stateMachine.GetCurrentLength());
        stateMachine.Travel("Riin_Jump_Footstool");
    }

    public void CancelJump()
    {
        if (velocity.Y <= MinJumpVelocity)
            velocity.Y = MinJumpVelocity;
        Jump_cancel = false;
    }
    #endregion
    #region Movement Wall
    void HandleWallStick(float delta)
    {
        if (IsOnWallOnly())
        {
            if (InputDirection.X == GetWallNormal().X && WallUnstickTime_Current > 0)
            {
                velocity.X = 0;
                WallUnstickTime_Current -= delta;
            }
            else
            {
                WallUnstickTime_Current = WallUnstickTime_Max;
            }
            if (WallStickTime_Current > 0)
            {
                velocity.Y = 0;
            }
            WallStickTime_Current -= delta;
        }
        else WallStickTime_Current = WallStickTime_Max;

    }

    void HandleLedgeClimb(float delta)
    {
        float minY = -23;
        float maxY = -64;
        float moveSpeed = 320;
        if (IsOnWall())
        {
            if (ClimbBox.IsColliding())
            {
                Vector2 temp = ClimbBox.Position;
                temp.Y = Mathf.MoveToward(temp.Y, maxY, delta * moveSpeed);
                ClimbBox.Position = temp;
            }
            else
            {
                Vector2 temp = ClimbBox.Position;
                temp.Y = Mathf.MoveToward(temp.Y, minY, delta * moveSpeed);
                ClimbBox.Position = temp;

                DoLedgeClimb();
            }
        }
    }

    void ScanForLedge()
    {
        float minY = -23;
        float maxY = -69;
        Vector2 temp = ClimbBox.Position;

        if (ClimbBox.IsColliding())
        {
            temp.Y = maxY;
            ClimbBox.Position = temp;

        }
        else if (GroundRay.IsColliding())
        {
            temp.Y = Mathf.Min(ToLocal(GroundRay.GetCollisionPoint()).Y - ClimbBox.Shape.GetRect().Size.Y / 2, minY);
            temp.Y = Mathf.Max(temp.Y, maxY) - 0.01f;
            ClimbBox.Position = temp;
            DoLedgeClimb();
        }
    }

    void DoLedgeClimb()
    {
        if (IsOnWall())
        {
            if (!IsOnFloor() && (HandleWall() == LedgeInteraction.Head || HandleWall() == LedgeInteraction.Shoulder))
            {
                Position += new Vector2(collider.Shape.GetRect().Size.Y / 4 * forward, ClimbBox.Position.Y);
                Position = new Vector2(Position.X, GroundRay.GetCollisionPoint().Y);
                Velocity = new Vector2(Velocity.X, 0);
                stateMachine.Start("Riin_LedgeClimb_Full");
            }
            if (HandleWall() == LedgeInteraction.Hip)
            {
                Position += new Vector2(collider.Shape.GetRect().Size.Y / 4 * forward, ClimbBox.Position.Y);
                Position = new Vector2(Position.X, GroundRay.GetCollisionPoint().Y);
                Velocity = new Vector2(Velocity.X, 0);
                stateMachine.Start("Riin_LedgeClimb_Hip");
            }
            if (HandleWall() == LedgeInteraction.Foot || HandleWall() == LedgeInteraction.Knee)
            {
                Position += new Vector2(collider.Shape.GetRect().Size.Y / 4 * forward, ClimbBox.Position.Y);
                Position = new Vector2(Position.X, GroundRay.GetCollisionPoint().Y);
                Velocity = new Vector2(Velocity.X, 0);
                stateMachine.Start("Riin_LedgeStep");
            }
        }
    }

    LedgeInteraction HandleWall()
    {
        bool CanWallStick = true;
        for (int i = 0; i < ClimbRays.Length; i++)
        {
            RayCast2D ray = ClimbRays[i];
            if (!ray.IsColliding())
            {
                CanWallStick = false;
                break;
            }
        }
        if (CanWallStick)
        {
            return LedgeInteraction.Stick;
        }

        if (ClimbRays[0].IsColliding())
            return LedgeInteraction.Head;
        else if (ClimbRays[1].IsColliding())
            return LedgeInteraction.Shoulder;
        else if (ClimbRays[2].IsColliding())
            return LedgeInteraction.Hip;
        else if (ClimbRays[3].IsColliding())
            return LedgeInteraction.Knee;
        else if (ClimbRays[4].IsColliding())
            return LedgeInteraction.Foot;
        else return LedgeInteraction.None;
    }



    public bool IsLedgeClimbing()
    {
        return stateMachine.GetCurrentNode() == "Riin_LedgeClimb_Full"
            || stateMachine.GetCurrentNode() == "Riin_LedgeClimb_Hip"
            || stateMachine.GetCurrentNode() == "Riin_LedgeStep";
    }
    enum LedgeInteraction
    {
        Head,
        Shoulder,
        Hip,
        Knee,
        Foot,
        Stick,
        None
    }
    #endregion
    #region Combat
    public void Attack(Vector2 direction)
    {

        if (IsOnFloor())
        {
            if (direction.Y < -.5f)
            {
                weaponSystem.currentFirstWeapon.Attack_Up();
            }
            else if (direction.Y > .5f)
            {
                weaponSystem.currentFirstWeapon.Attack_Down();
            }
            else
            {
                weaponSystem.currentFirstWeapon.Attack_Forward();
            }
        }
        else
        {
            if (direction.Y < -.5f)
            {
                weaponSystem.currentFirstWeapon.Attack_Up_Airial();
            }
            else if (direction.Y > .5f)
            {
                weaponSystem.currentFirstWeapon.Attack_Down_Airial();
            }
            else
            {
                weaponSystem.currentFirstWeapon.Attack_Forward_Airial();
            }
        }
    }

    public void Parry()
    {
        if (IsOnFloor())
        {
            stateMachine.Travel("Riin_Parry");
            //weaponSystem.currentFirstWeapon.Parry();
        }
    }

    public bool IsAttackOver()
    {
        return attacking;
    }

    public bool IsRecovering()
    {
        return recovering;
    }
    public void HitCallback()
    {
        GD.Print("hit");
        Velocity = new Vector2(Velocity.X, -300f);

    }

    public override HitResult HandleHit(int damage, Vector2 knockback, float knockback_Duration, bool heavy)
    {
        if (isIFraming)
        {
            return HitResult.IFrame;
        }
        if (isParrying)
        {
            if (heavy)
            {
                animator.Advance(stateMachine.GetCurrentLength());
                stateMachine.Travel("Riin_Parry_Sword_Knockback_Loop");
                Timing.RunCoroutine(HandleKnockback(knockback.X, knockback_Duration));
                return HitResult.Parry;
            }
            else
            {
                return HitResult.Parry;
            }
        }
        if (heavy)
        {
            stateMachine.Travel("Riin_Hurt_Knockback_Start");
            Timing.RunCoroutine(HandleKnockback(knockback.X * 1.5f, knockback_Duration));
            Velocity = new Vector2(Velocity.X, -200);
            health_current -= damage;
            if (health_current <= 0) HandleDeath();
            HandleHit(damage);
            return HitResult.Hit_Heavy;
        }
        else
        {
            Timing.RunCoroutine(HandleKnockback(knockback.X, knockback_Duration));
            HandleHit(damage);
            return HitResult.Hit_Heavy;
        }
    }

    public IEnumerator<double> SlowmotionCoroutine(float length, float strength)
    {
        Mathf.Clamp(strength, 1, 100);
        int targetSlowmotionTimeInFrames = (int)(Engine.GetFramesPerSecond() * length);
        int targetFootstoolFrames = targetSlowmotionTimeInFrames / 2;
        Engine.TimeScale = 1 / strength;
        for (int i = 0; i < targetSlowmotionTimeInFrames; i++)
        {
            if (!IsOnFloor() && Velocity.Y > 0)
            {
                Velocity = new Vector2(Velocity.X, 0);

            }
            if (i >= targetFootstoolFrames)
            {
                canFootstool = true;
            }
            yield return Timing.WaitForOneFrame;
        }
        canFootstool = false;
        Engine.TimeScale = 1f;
    }

    public IEnumerator<double> HandleKnockback(float knockback, float duration = 1)
    {
        int knockbackTimeInFrames = (int)(duration * Engine.GetFramesPerSecond());
        lockDirection = true;
        inKnockback = true;
        InputManager.BlockInput_All = true;

        for (int i = 0; i < knockbackTimeInFrames; i++)
        {
            Velocity = new Vector2(knockback, Velocity.Y);
            knockback = (float)Mathf.Lerp(knockback, 0, 1 / Engine.GetFramesPerSecond() * 1.5);
            //GD.Print(knockback);
            MoveAndSlide();

            yield return Timing.WaitForOneFrame;
        }
        Velocity = Vector2.Zero;
        inKnockback = false;
        while (stateMachine.GetCurrentNode().ToString().EndsWith("Knockback_End") || stateMachine.GetCurrentNode().ToString().EndsWith("Knockback_Loop"))
        {
            yield return Timing.WaitForOneFrame;
        }

        lockDirection = false;
        InputManager.BlockInput_All = false;
    }

    void CancelKnockback()
    {
        Timing.KillCoroutines();
        inKnockback = false;
        lockDirection = false;
        InputManager.BlockInput_All = false;
    }
    public void FreezePosition(bool b)
    {
        CancelKnockback();
        positionFrozen = b;
    }

    public bool isInKnockback()
    {
        return inKnockback;
    }
    #endregion    
}

