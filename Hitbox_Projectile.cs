using Godot;
using MEC;
using System;

public partial class Hitbox_Projectile : Node2D
{
    [Export] public Hurtable hitboxOwner;
    [Export] public string attackName;
    [Export] public int damage;
    [Export] public Vector2 knockback;
    [Export] public float knockback_Duration;
    [Export] public bool heavy;
    [Export] public float hitlag_Length;
    [Export] public float hitlag_Strength;

    public delegate void OnHitDelegate(Node2D receiver);
    public OnHitDelegate onHit;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        if (hitboxOwner == null)
        {
            hitboxOwner = GetParent<CharacterBody2D_Controller>();
        }
        //Monitoring = false;
        onHit = OnHitPlayer;
        //AreaEntered += OnHurtboxEntered;

    }

    public void SetupProjectile()
    {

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
        onHit(receiver);
    }

    public void OnHitPlayer(Node2D receiver)
    {
        Hurtbox hurtbox = (Hurtbox)receiver;
        if (!hurtbox.GetCollisionLayerValue(1)) return;

        Vector2 appliedKnockback = new Vector2(knockback.X * Mathf.Sign(hurtbox.hurtboxOwner.Position.X - hitboxOwner.Position.X), knockback.Y);
        HitResult hitResult = hurtbox.RegisterHit(damage, appliedKnockback, knockback_Duration, heavy);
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
        Vector2 appliedKnockback = new Vector2(knockback.X * Mathf.Sign(hurtbox.hurtboxOwner.Position.X - hitboxOwner.Position.X), knockback.Y);

        hurtbox.RegisterHit(damage, appliedKnockback, knockback_Duration, heavy);
        //GD.Print(damage, appliedKnockback, heavy);
        
        //hitboxOwner.HitCallback();
    }

    void OnParried()
    {
        //GD.Print("parried");
        //onHit = OnHitEnemy;
    }

    //void OnHurtboxEntered(Area2D hurtbox)
    //{
    //    GD.Print(hurtbox.Name);

    //}
}
