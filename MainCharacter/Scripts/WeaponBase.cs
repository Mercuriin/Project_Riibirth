using Godot;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
//Base Weapon Class to implement the fundamental rules of what a weapon can and must be able to do.
//Implemented in a way to allow quick, easy implementation of weapons and their respective attacks and attackData through the Godot-Editor
public partial class WeaponBase : Node2D
{
    [Export] public CharacterBody2D_Controller player;
    [Export] public Hitbox_Player hitbox;
    [Export] public string weaponName;
    [Export] public Attack[] attackData;
    [Export] public Attack[] attacksForward;
    [Export] public Attack attackUp;
    [Export] public Attack attackDown;
    [Export] public Attack attackDownAirial;
    [Export] public Attack attackUpAirial;
    [Export] public Attack attackForwardAirial;
    [Export] public Attack attackSpecial;
    [Export] public float attackStringContinueTime_max = 1;
    public int attackStringCount = 2;
    protected int currentAttackStringIndex = 1;
    protected float attackStringContinueTime_current = 0;

    protected AnimationTree animator;
    protected AnimationNodeStateMachinePlayback stateMachine;
    protected AnimationNodeStateMachinePlayback subStateMachine;

    [Export] Sprite2D model;
    [Export] Texture2D spriteSheet;
    [Export] int hframes;
    [Export] int vframes;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        animator = GetNode<AnimationTree>("../../AnimationTree");
        stateMachine = (AnimationNodeStateMachinePlayback)GetNode<AnimationTree>("../../AnimationTree").Get("parameters/playback");
        subStateMachine = (AnimationNodeStateMachinePlayback)GetNode<AnimationTree>("../../AnimationTree").Get($"parameters/{weaponName}/playback");
        attackStringCount = attacksForward.Length;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        CooldownAttackStringContinueTime((float)delta);
    }
    public virtual void Attack_Forward()
    {
        int attackIdx = currentAttackStringIndex - 1;
        Setup_Attack(attackIdx);
        // stateMachine.Travel($"Riin_Attack_{weaponName}_{attackData[0].name.Split("_")[0]}_0{currentAttackStringIndex}");
        // Nested
        // subStateMachine.Start($"Forward_0{currentAttackStringIndex}");
        // stateMachine.Travel(weaponName);

        // Grouped
        stateMachine.Travel($"{weaponName}/Forward_0{currentAttackStringIndex}");

        // subStateMachine.Travel($"Forward_0{currentAttackStringIndex}");
        //AdvanceAttackString(); //now called in animator on animation start
    }
    public virtual void Attack_Up()
    {
        Setup_Attack(attackUp);

        // Nested
        // subStateMachine.Start("Up");
        // stateMachine.Travel(weaponName);

        // Grouped
        stateMachine.Travel($"{weaponName}/Up");
    }
    public virtual void Attack_Down()
    {
        // int attackIdx = 1 + attackStringCount;
        Setup_Attack(attackDown);

        // Nested
        // subStateMachine.Start("Down");
        // stateMachine.Travel(weaponName);

        // Grouped
        stateMachine.Travel($"{weaponName}/Down");

        // subStateMachine.Travel("Down");
        // stateMachine.Travel($"Riin_Attack_{weaponName}_{attackData[attackIdx].name}");
    }
    public virtual void Attack_Forward_Airial()
    {
        // int attackIdx = 2 + attackStringCount;
        Setup_Attack(attackForwardAirial);
        // Nested
        // subStateMachine.Start("Forward_Airial");
        // stateMachine.Travel(weaponName);

        // Grouped
        stateMachine.Travel($"{weaponName}/Forward_Airial");

        // subStateMachine.Travel("Forward_Airial");
        // stateMachine.Travel($"Riin_Attack_{weaponName}_{attackData[attackIdx].name}");
    }
    public virtual void Attack_Up_Airial()
    {
        // int attackIdx = 3 + attackStringCount;
        Setup_Attack(attackUpAirial);
        // Nested
        // subStateMachine.Start("Up_Airial");
        // stateMachine.Travel(weaponName);

        // Grouped
        stateMachine.Travel($"{weaponName}/Up_Airial");

        // subStateMachine.Travel("Up_Airial");
        // stateMachine.Travel($"Riin_Attack_{weaponName}_{attackData[attackIdx].name}");
    }
    public virtual void Attack_Down_Airial()
    {
        // int attackIdx = 4 + attackStringCount;
        Setup_Attack(attackDownAirial);
        // Nested
        // subStateMachine.Start("Down_Airial");
        // stateMachine.Travel(weaponName);

        // Grouped
        stateMachine.Travel($"{weaponName}/Down_Airial");

        // stateMachine.Travel(weaponName);
        // subStateMachine.Travel("Down_Airial");
        // stateMachine.Travel($"Riin_Attack_{weaponName}_{attackData[attackIdx].name}");
    }
    public virtual void Attack_Special()
    {
        // int attackIdx = 5 + attackStringCount;
        Setup_Attack(attackSpecial);
        // Nested
        // subStateMachine.Start("Special");
        // stateMachine.Travel(weaponName);

        // Grouped
        stateMachine.Travel($"{weaponName}/Special");

        // stateMachine.Travel(weaponName);
        // subStateMachine.Travel("Special");
        // stateMachine.Travel("Special");
    }

    public void Setup_Attack(int attackIdx)
    {
        Attack attack = attackData[attackIdx];
        hitbox.Setup(attack.name, attack.damage, attack.knockback, attack.heavy, attack.hitlag_Length, attack.hitlag_Strength);
    }

    public void Setup_Attack(Attack attack)
    {
        hitbox.Setup(attack.name, attack.damage, attack.knockback, attack.heavy, attack.hitlag_Length, attack.hitlag_Strength);
    }
    public virtual void Dodge()
    {
        stateMachine.Travel($"Riin_Attack_{weaponName}_dodge");
    }
    public virtual void Parry()
    {
        stateMachine.Travel($"Riin_Attack_{weaponName}_parry");
    }

    //gets called on animation start, rather than on input. Considering to create onAttackStarted event instead.
    public virtual void AdvanceAttackString()
    {
        attackStringContinueTime_current = attackStringContinueTime_max;
        currentAttackStringIndex = (currentAttackStringIndex % attackStringCount) + 1;
        // could be refactored to prevent modulo and instead just reset to 0 on reaching attackStringCount for performances sake
        // likely unnecessary due to very low call count
    }
    public virtual void CooldownAttackStringContinueTime(float delta)
    {
        attackStringContinueTime_current -= delta;
        if (attackStringContinueTime_current < 0)
        {
            currentAttackStringIndex = 1;
        }
    }

    // Considered using an Enum to refactor the use of hardcoded integers in Attack Calls.
    // Proofed weird to implement, due to varying Forward Attack Count, which either
    // - shifts enum indexes,
    // - just ignores the existance of FORWARD,
    // - or implements a static amount of FORWARD_X enums, that's likely too large for most weapon types.
    // Revisit eventually
    //enum AttackType
    //{
    //    FORWARD,
    //    UP,
    //    DOWN,
    //    FORWARD_ARIAL,
    //    UP_ARIAL,
    //    DOWN_ARIAL,
    //}
}
