using Godot;
using System;

public partial class InputManager : Node2D
{
	[Export] public CharacterBody2D_Controller Player;
	public delegate void InputActionDelegate();
	public static InputActionDelegate attackInput_pressed;
	public static InputActionDelegate attackInput_released;
	public static InputActionDelegate jumpInput_pressed;
	public static InputActionDelegate jumpInput_released;
	public static InputActionDelegate dodgeInput;
	public static InputActionDelegate parryInput;
	public static InputActionDelegate specialInput;
	public static InputActionDelegate weaponSwapInput;
	public static bool BlockInput_All { set; get; }
	public static bool BlockInput_Movement {  set; get; }
	public static bool BlockInput_Combat { set; get; }
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
		BlockInput_All = false;
        attackInput_pressed = OnAttackInput_Pressed;
        attackInput_released = OnAttackInput_Released;
        jumpInput_pressed = OnJumpInput_Pressed;
        jumpInput_released = OnJumpInput_Released;
        dodgeInput = OnDodgeInput;
		parryInput = OnParryInput;
		specialInput = OnSpecialInput;
		weaponSwapInput = OnWeaponSwapInput;
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		OnMovementInput();
    }

	void OnMovementInput()
	{
		if (BlockInput_Movement || BlockInput_All) 
			Player.InputDirection = Vector2.Zero;
		else 
			Player.InputDirection = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
    }

	void OnAttackInput_Pressed()
	{
        Vector2 InputDirection = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		Player.Attack(InputDirection);		
    }
    void OnAttackInput_Released()
    {        
        
    }

    void OnJumpInput_Pressed()
	{
		//Player.HandleJump();
		Player.Jump_start = true;
	}
    void OnJumpInput_Released()
    {
		Player.Jump_cancel = true;
    }
    void OnDodgeInput()
	{

	}

	void OnParryInput()
	{
		Player.Parry();
	}

	void OnSpecialInput()
	{
		Player.weaponSystem.currentFirstWeapon.Attack_Special();
	}

	void OnWeaponSwapInput()
	{
		Player.weaponSystem.QuickSwapWeapon();
	}
    public override void _Input(InputEvent @event)
    {        
        base._Input(@event);       
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        base._Input(@event);
		if (BlockInput_All) return;
		
		if (@event.IsActionPressed("attack"))
		{
			attackInput_pressed();			
		}
        if (@event.IsActionReleased("attack"))
        {
            attackInput_released();
        }
        if (@event.IsActionPressed("parry"))
        {
            parryInput();
        }
        if (@event.IsActionPressed("quickswap"))
		{			
			weaponSwapInput();
		}
		if (@event.IsActionPressed("special"))
		{
			specialInput();
		}
		if (BlockInput_Movement) return;

		if (@event.IsActionPressed("jump"))
		{
			jumpInput_pressed();
		}
		if(@event.IsActionReleased("jump"))
		{
			jumpInput_released();
		}
	}

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        base._UnhandledKeyInput(@event);
		if (BlockInput_All) return;

    }
}
