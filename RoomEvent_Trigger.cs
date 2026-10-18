using Godot;
using MEC;
using System;

public partial class RoomEvent_Trigger : Area2D
{	
	[Export] public GameManager GameManager { get; set; }
	[Export] public BossEnemy_GiantSlime GiantSlime { get; set; }
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
		BodyEntered += OnPlayerEntered;
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	void OnPlayerEntered(Node2D Player)
	{
        GiantSlime.Spawn();
        Timing.RunCoroutine(GameManager.Camera_ZoomOut());
	}
}
