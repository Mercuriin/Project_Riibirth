using Godot;
using System;
using System.Collections;
using MEC;
using System.Collections.Generic;

public partial class Hitbox_Player : Area2D
{
	[Export] public CharacterBody2D_Controller hitboxOwner;
	[Export] public string attackName;
	[Export] public int damage;
	[Export] public Vector2 knockback;
	[Export] public float knockback_Duration;
	[Export] public bool heavy;
	[Export] public float hitlag_Length;
	[Export] public float hitlag_Strength;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if(hitboxOwner == null) 
		{ 
			hitboxOwner = GetParent<CharacterBody2D_Controller>();
		}
		Monitoring = false;
		AreaEntered += OnHurtboxEntered;
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void Setup(string attackName, int damage, Vector2 knockback, bool heavy, float hitlag_Length, float hitlag_Strength)
	{
		this.attackName = attackName;
		this.damage = damage;
		this.knockback = knockback;
		this.heavy = heavy;
		this.hitlag_Length = hitlag_Length;
		this.hitlag_Strength = hitlag_Strength;
	}

	void OnHurtboxEntered(Node2D receiver)
	{				
		
        //hitboxOwner.HitCallback();
    }

	void OnHurtboxEntered(Area2D receiver)
	{
		//GD.Print(hurtbox.Name);
        Hurtbox hurtbox = (Hurtbox)receiver;
        if (!hurtbox.GetCollisionLayerValue(2)) return;
        Vector2 appliedKnockback = new Vector2(knockback.X * Mathf.Sign(hurtbox.hurtboxOwner.Position.X - hitboxOwner.Position.X), knockback.Y);

        hurtbox.RegisterHit(damage, appliedKnockback, knockback_Duration, heavy);
        //GD.Print(damage, appliedKnockback, heavy);
        Timing.RunCoroutine(hitboxOwner.SlowmotionCoroutine(.2f, 5f));
    }

	
}
