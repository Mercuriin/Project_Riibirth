using Godot;
using System;

public partial class GiantSlime_FragmentDroplet : CharacterBody2D
{
    public float gravity = 0;
	CollisionShape2D collisionShape;
	Vector2 velocity;
	Sprite2D sprite;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
		sprite = GetNode<Sprite2D>("Sprite2D");
		collisionShape = GetNode<CollisionShape2D>("CollisionShape2D");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		velocity.Y += gravity * (float)delta;
		Velocity = velocity;
		MoveAndSlide();
	}
	public void ActivateGravity()
	{
		gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
    }
	public void Spawn()
	{
		velocity = Vector2.Zero;
        SetProcess(true);
        SetPhysicsProcess(true);
		collisionShape.SetDeferred("disabled", false);
        sprite.Show();
    }

	public void Despawn()
	{
		SetProcess(false);
		SetPhysicsProcess(false);
		sprite.Hide();
        collisionShape.SetDeferred("disabled", true);
    }
}
