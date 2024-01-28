using Godot;
using System;

public partial class WeaponSystem : Node2D
{
	[Export] public WeaponBase currentFirstWeapon;
	[Export] public WeaponBase currentSecondWeapon;
	[Export] public WeaponBase[] weapons;
	[Export] public float quickswapCooldown_max;
	[Export] public float quickswapCooldown_current;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		weapons = new WeaponBase[GetChildCount()];
		int counter = 0;
		foreach (var child in GetChildren())
		{
			weapons[0] = child as WeaponBase;
			counter++;
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		quickswapCooldown_current -= (float) delta;
	}

	public void QuickSwapWeapon()
	{
		GD.Print(quickswapCooldown_current);
		if (quickswapCooldown_current > 0) return;
        GD.Print("quickswap");
        var tempWeapon = currentFirstWeapon;
		currentFirstWeapon = currentSecondWeapon; 
		currentSecondWeapon = tempWeapon;
		quickswapCooldown_current = quickswapCooldown_max;
	}
}
