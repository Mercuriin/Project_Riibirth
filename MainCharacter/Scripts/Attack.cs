using Godot;
using System;

public partial class Attack : Node2D
{
	[Export] public string name;
	[Export] public Vector2 knockback;
	[Export] public int damage;
	[Export] public bool heavy;
	[Export] public float hitlag_Length;
	[Export] public float hitlag_Strength;
}
