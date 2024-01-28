using Godot;
using MEC;
using System;
using static System.Net.Mime.MediaTypeNames;

public partial class Projectile : Area2D
{
    [Export] public int Damage { get; set; }
    [Export] public Vector2 Knockback { get; set; }
    [Export] public float Knockback_Duration { get; set; }
    [Export] public bool Heavy { get; set; }
    [Export] public float Hitlag_Length { get; set; }
    [Export] public float Hitlag_Strength { get; set; }
    [Export] public float Speed { get; set; }
    public Vector2 Direction { get; set; }
    public Vector2 Velocity { get; private set; }
    public float Lifetime_Current { get; set; }
    [Export] public float Lifetime_Max { get; set; }
	[Export] public Node ProjectileOwner { get; set; }
	[Export] public Node OnHitEffect { get; set; }

    public delegate void OnHitDelegate(Node2D receiver);
    public OnHitDelegate onHit;

    CollisionShape2D collisionShape;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
        Monitoring = true;
        onHit = OnHitPlayer;
        AreaEntered += OnHurtboxEntered;
        collisionShape = GetNode<CollisionShape2D>("Hitbox");
        //BodyEntered += OnHurtboxEntered;
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Move(delta);
        Lifetime_Current -= (float)delta;
        if (Lifetime_Current < 0)
        {
            Lifetime_Current = 0;
            Despawn();
        }
	}

	public void Move(double delta)
	{
        Velocity = Direction * Speed;
		Translate(Velocity * (float) delta);
	}

	public void OnParried()
	{
		Direction = -Direction;
        onHit = OnHitEnemy;
    }

	public void OnHit()
	{

	}

	public void Spawn(Vector2 position, Vector2 direction)
	{
        
        SetPhysicsProcess(true);
        SetProcess(true);
        collisionShape.SetDeferred("disabled", false);
        Show();
        Position = position;
        Direction = direction;
        Lifetime_Current = Lifetime_Max;
        Detach();
    }

	public void Despawn()
	{
		SetPhysicsProcess(false);
		SetProcess(false);
        collisionShape.SetDeferred("disabled", true);
        Hide();
        Reattach();
	}

    public void Detach()
    {
        Reparent(GetTree().CurrentScene);
    }

    public void Reattach()
    {
        Reparent(ProjectileOwner);
        SetPhysicsProcess(false);
        SetProcess(false); 
    }

    void OnHurtboxEntered(Node2D receiver)
    {
        onHit(receiver);
    }

    public void OnHitPlayer(Node2D receiver)
    {
        Hurtbox hurtbox = (Hurtbox)receiver;
        if (!hurtbox.GetCollisionLayerValue(1)) return;

        Vector2 appliedKnockback = new Vector2(Knockback.X * Mathf.Sign(hurtbox.hurtboxOwner.Position.X - Position.X), Knockback.Y);
        HitResult hitResult = hurtbox.RegisterHit(Damage, appliedKnockback, Knockback_Duration, Heavy);
        if (hitResult == HitResult.None || hitResult == HitResult.IFrame)
        {
            return;
        }
        if (hitResult == HitResult.Parry)
        {
            OnParried();
        }
    }

    public void OnHitEnemy(Node2D receiver)
    {
        Hurtbox hurtbox = (Hurtbox)receiver;
        if (!hurtbox.GetCollisionLayerValue(2)) return;
        Vector2 appliedKnockback = new Vector2(Knockback.X * Mathf.Sign(hurtbox.hurtboxOwner.Position.X - Position.X), Knockback.Y);

        hurtbox.RegisterHit(Damage, appliedKnockback, Knockback_Duration, Heavy);
        //GD.Print(damage, appliedKnockback, heavy);

        //hitboxOwner.HitCallback();
    }
}
