using Godot;
using System;

public partial class Hurtable : CharacterBody2D
{
	[Export] public float health_max;
	[Export] public float health_current;
	[Export] public bool isDead;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		health_current = health_max;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}

	public virtual HitResult HandleHit(int damage)
	{		
        health_current -= damage;
		if (health_current <= 0)
		{
			HandleDeath();
		}
		return HitResult.Hit_Light;
	}

    public virtual HitResult HandleHit(int damage, Vector2 knockback)
    {
        health_current -= damage;
        if (health_current <= 0)
        {
            HandleDeath();
        }
        return HitResult.Hit_Light;
    }

	public virtual HitResult HandleHit(int damage, Vector2 knockback, float knockback_Duration, bool heavy)
	{
		HandleHit(damage, knockback);
        return heavy ? HitResult.Hit_Heavy : HitResult.Hit_Light;
    }

    public virtual void HandleDeath()
	{
		isDead = true;
		OnDeath();
	}

	public virtual void OnDeath()
	{

	}

	public virtual void Despawn()
	{
		Hide();
		SetProcess(false);
		SetProcessInput(false);
		SetPhysicsProcess(false);
	}

	public virtual void Spawn()
	{
        isDead = false;
        Show();
        SetProcess(true);
        SetPhysicsProcess(true);
    }

	
}
public enum HitResult
{
    Hit_Light,
    Hit_Heavy,
    IFrame,
    Parry,
	None
}