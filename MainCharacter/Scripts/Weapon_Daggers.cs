using Godot;
using System;

public partial class Weapon_Daggers : WeaponBase
{
    [Export] public bool swapFinesseTalent;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready();
	}

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        base._Process(delta);
        if (swapFinesseTalent)
        {
            player.weaponSystem.currentSecondWeapon.CooldownAttackStringContinueTime((float)delta);
        }
    }

    public override void Attack_Forward()
    {
        base.Attack_Forward();
         
    }

    public override void Attack_Up()
    {
        //subStateMachine.Start($"Riin_Attack_{weaponName}_{attacks[1]}");
        base.Attack_Up();
    }

    public override void Attack_Down()
    {
        base.Attack_Down();
    }

    public override void Attack_Forward_Airial()
    {
        base.Attack_Forward_Airial();
    }

    public override void Attack_Up_Airial()
    {
        base.Attack_Up_Airial();
    }

    public override void Attack_Down_Airial()
    {
        base.Attack_Down_Airial();
    }

    public override void Attack_Special()
    {
        base.Attack_Special();
    }

    public override void Dodge()
    {
        base.Dodge();
    }

    public override void Parry()
    {
        base.Parry();
    }

    public override void AdvanceAttackString()
    {
        base.AdvanceAttackString();
        if (swapFinesseTalent && currentAttackStringIndex < player.weaponSystem.currentSecondWeapon.attackStringCount)
        {
            player.weaponSystem.currentSecondWeapon.AdvanceAttackString();
        }
    }
}
