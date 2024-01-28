using Godot;
using System;

public partial class Hurtbox : Area2D
{
	[Export] public Hurtable hurtboxOwner;
	CollisionShape2D collisionShape;
	//[Export] public Shape2D shape;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (hurtboxOwner == null) 
		{ 
			hurtboxOwner = GetParent<Hurtable>();
		}
		collisionShape = GetNode<CollisionShape2D>("CollisionShape2D");
		
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}

	public HitResult RegisterHit(int damage, Vector2 knockback, float knockback_Duration, bool heavy)
	{
		return hurtboxOwner.HandleHit(damage, knockback, knockback_Duration, heavy);
	}

	public void SetDisabled(bool disabled)
	{
		collisionShape.SetDeferred("disabled", disabled);
    }
}
