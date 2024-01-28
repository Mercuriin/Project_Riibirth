using Godot;
using System;

public partial class WeaponBase : Node2D
{
    [Export] public CharacterBody2D_Controller player;
    [Export] public Hitbox_Player hitbox;
    [Export] public string weaponName;
	[Export] public string[] attacks;
    [Export] public Attack[] attackData;
    [Export] public float attackStringContinueTime_max = 1;
    [Export] public int attackStringCount = 2;
    protected int currentAttackStringIndex = 1;        
    protected float attackStringContinueTime_current = 0;

    protected AnimationTree animator;
    protected AnimationNodeStateMachinePlayback stateMachine;
    protected AnimationNodeStateMachinePlayback subStateMachine;

    
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
        animator = GetNode<AnimationTree>("../../AnimationTree");
        stateMachine = (AnimationNodeStateMachinePlayback)GetNode<AnimationTree>("../../AnimationTree").Get("parameters/playback");       
        subStateMachine = (AnimationNodeStateMachinePlayback)GetNode<AnimationTree>("../../AnimationTree").Get($"parameters/{weaponName}/playback");
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
        CooldownAttackStringContinueTime((float) delta);
    }
    public virtual void Attack_Forward()
    {
        int attackID = currentAttackStringIndex - 1;
        hitbox.Setup(attackData[attackID].name, attackData[attackID].damage, attackData[attackID].knockback, attackData[attackID].heavy, attackData[attackID].hitlag_Length, attackData[attackID].hitlag_Strength);
        stateMachine.Travel($"Riin_Attack_{weaponName}_{attackData[0].name.Split("_")[0]}_0{currentAttackStringIndex}");
        //stateMachine.Travel($"Riin_Attack_{weaponName}_{attacks[0]}_0{currentAttackStringIndex}");
        //AdvanceAttackString();
    }
    public virtual void Attack_Up()
	{
        int attackID = 0 + attackStringCount;
        hitbox.Setup(attackData[attackID].name, attackData[attackID].damage, attackData[attackID].knockback, attackData[attackID].heavy, attackData[attackID].hitlag_Length, attackData[attackID].hitlag_Strength);
        stateMachine.Travel($"Riin_Attack_{weaponName}_{attackData[attackID].name}");
        //stateMachine.Travel($"Riin_Attack_{weaponName}_{attacks[1]}");
    }
    public virtual void Attack_Down()
	{
        int attackID = 0 + attackStringCount;
        hitbox.Setup(attackData[attackID].name, attackData[attackID].damage, attackData[attackID].knockback, attackData[attackID].heavy, attackData[attackID].hitlag_Length, attackData[attackID].hitlag_Strength);
        stateMachine.Travel($"Riin_Attack_{weaponName}_{attackData[1 + attackStringCount].name}");
        //stateMachine.Travel($"Riin_Attack_{weaponName}_{attacks[2]}");
    }
    public virtual void Attack_Forward_Airial()
    {
        int attackID = 0 + attackStringCount;
        hitbox.Setup(attackData[attackID].name, attackData[attackID].damage, attackData[attackID].knockback, attackData[attackID].heavy, attackData[attackID].hitlag_Length, attackData[attackID].hitlag_Strength);
        stateMachine.Travel($"Riin_Attack_{weaponName}_{attackData[2 + attackStringCount].name}");
        //stateMachine.Travel($"Riin_Attack_{weaponName}_{attacks[3]}");
    }
    public virtual void Attack_Up_Airial()
	{
        int attackID = 0 + attackStringCount;
        hitbox.Setup(attackData[attackID].name, attackData[attackID].damage, attackData[attackID].knockback, attackData[attackID].heavy, attackData[attackID].hitlag_Length, attackData[attackID].hitlag_Strength);
        stateMachine.Travel($"Riin_Attack_{weaponName}_{attackData[3 + attackStringCount].name}");
        //stateMachine.Travel($"Riin_Attack_{weaponName}_{attacks[4]}");
    }
    public virtual void Attack_Down_Airial()
	{
        int attackID = 0 + attackStringCount;
        hitbox.Setup(attackData[attackID].name, attackData[attackID].damage, attackData[attackID].knockback, attackData[attackID].heavy, attackData[attackID].hitlag_Length, attackData[attackID].hitlag_Strength);
        stateMachine.Travel($"Riin_Attack_{weaponName}_{attackData[4 + attackStringCount].name}");
        //stateMachine.Travel($"Riin_Attack_{weaponName}_{attacks[5]}");
    }
    public virtual void Attack_Special()
	{
        int attackID = 0 + attackStringCount;
        hitbox.Setup(attackData[attackID].name, attackData[attackID].damage, attackData[attackID].knockback, attackData[attackID].heavy, attackData[attackID].hitlag_Length, attackData[attackID].hitlag_Strength);
        stateMachine.Travel($"Riin_Attack_{weaponName}_{attackData[5 + attackStringCount].name}");
        //stateMachine.Travel($"Riin_Attack_{weaponName}_{attacks[6]}");
    }
    public virtual void Dodge()
	{
        //stateMachine.Travel($"Riin_Attack_{weaponName}_{attackData[6 + attackStringCount].name}");
        stateMachine.Travel($"Riin_Attack_{weaponName}_dodge");
    }
    public virtual void Parry()
	{
        //stateMachine.Travel($"Riin_Attack_{weaponName}_{attackData[7 + attackStringCount].name}");
        stateMachine.Travel($"Riin_Attack_{weaponName}_parry");
    }
    public virtual void AdvanceAttackString()
    {
        attackStringContinueTime_current = attackStringContinueTime_max;
        currentAttackStringIndex = (currentAttackStringIndex % attackStringCount) + 1;
    }
    public virtual void CooldownAttackStringContinueTime(float delta)
    {
        attackStringContinueTime_current -= delta;
        if (attackStringContinueTime_current < 0)
        {
            currentAttackStringIndex = 1;
        }
    }
}
