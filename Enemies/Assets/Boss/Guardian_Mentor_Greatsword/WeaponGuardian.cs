using Godot;
using System;

public partial class WeaponGuardian : CharacterBody2D
{
	[Export] public CharacterBody2D_Controller Player { get; set; }

	[Export] public float AttackRange { get; set; }
	[Export] public float RetreatRange { get; set; }

    AnimationNodeStateMachinePlayback stateMachine;
    AnimationTree animator;

	bool aggressive;

    public const float Speed = 80.0f;
	public const float JumpVelocity = -400.0f;

	// Get the gravity from the project settings to be synced with RigidBody nodes.
	public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
    public override void _Ready()
	{
        animator = GetNode<AnimationTree>("./AnimationTree");
        stateMachine = (AnimationNodeStateMachinePlayback)animator.Get("parameters/playback");
    }

    public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
			velocity.Y += gravity * (float)delta;

		Vector2 direction = Position.DirectionTo(Player.Position);
		if (direction != Vector2.Zero)
		{
			velocity.X = direction.X * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
		}

		Velocity = velocity;

		if (aggressive)
		{
			if (Position.DistanceTo(Player.Position) >= AttackRange)
			{
				if (stateMachine.GetCurrentNode() == "Idle_Armed_1")
					stateMachine.Travel("Step_1");
				else if (stateMachine.GetCurrentNode() == "Idle_Armed_2")
					stateMachine.Travel("Step_2");
			}
			else
			{
				stateMachine.Travel("Slash_1");
			}
		} 
		else
		{
            if (Position.DistanceTo(Player.Position) <= RetreatRange)
            {
                if (stateMachine.GetCurrentNode() == "Idle_Armed_1")
                    stateMachine.Travel("Step_2_Back");
                else if (stateMachine.GetCurrentNode() == "Idle_Armed_2")
                    stateMachine.Travel("Step_1_Back");
            }
        }
		Move();
	}

	void Attack()
	{

	}

	void Move() 
	{ 
		if(stateMachine.GetCurrentNode() == "Step_1" || stateMachine.GetCurrentNode() == "Step_2")
		{
            MoveAndSlide();
        }
	}

}
