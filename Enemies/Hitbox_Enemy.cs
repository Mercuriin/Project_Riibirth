using Godot;
using System;
using System.Collections;
using MEC;
using System.Collections.Generic;

public partial class Hitbox_Enemy : Area2D
{
    [Export] public EnemyBase hitboxOwner;
    [Export] public string attackName;
    [Export] public int damage;
    [Export] public Vector2 knockback;
    [Export] public float knockback_Duration;
    [Export] public bool heavy;
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        if (hitboxOwner == null)
        {
            GD.Print(GetParent());
            hitboxOwner = GetParent<EnemyBase>();
        }
        Monitoring = true;
        //BodyEntered += OnHurtboxEntered;
        AreaEntered += OnHurtboxEntered;
        
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
    }

    public void Setup(string attackName, int damage, Vector2 knockback, bool heavy)
    {
        this.attackName = attackName;
        this.damage = damage;
        this.knockback = knockback;
        this.heavy = heavy;
    }

    //void OnHurtboxEntered(Node2D receiver)
    //{
    //    GD.Print("hit");
    //    Hurtbox hurtbox = (Hurtbox)receiver;
    //    if (!hurtbox.GetCollisionLayerValue(1)) return;

    //    Vector2 appliedKnockback = new Vector2(knockback.X * Mathf.Sign(hurtbox.hurtboxOwner.Position.X - hitboxOwner.Position.X), knockback.Y);

    //    hurtbox.RegisterHit(damage, appliedKnockback, heavy);
    //    //GD.Print(damage, appliedKnockback, heavy);
    //    //Timing.RunCoroutine(hitboxOwner.SlowmotionCoroutine());
    //    //hitboxOwner.HitCallback();
    //}

    void OnHurtboxEntered(Area2D receiver)
    {
        Hurtbox hurtbox = (Hurtbox)receiver;
        if (!hurtbox.GetCollisionLayerValue(1)) return;
        GD.Print(hurtbox.Name, hitboxOwner.Name);

        Vector2 appliedKnockback = new Vector2(knockback.X * Mathf.Sign(hurtbox.hurtboxOwner.Position.X - hitboxOwner.Position.X), knockback.Y);

        HitResult hitResult = hurtbox.RegisterHit(damage, appliedKnockback, knockback_Duration, heavy);
        if (hitResult != HitResult.None || hitResult != HitResult.IFrame)
        {
            hitboxOwner.HitCallback();
        }
        GD.Print("hit");
    }
    
}
