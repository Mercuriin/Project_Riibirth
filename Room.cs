using Godot;
using System;

public partial class Room : Area2D
{
	public RectangleShape2D collider;
	[Signal] public delegate void PlayerEnteredEventHandler(Node2D emittingRoom);
    [Signal] public delegate void PlayerExitedEventHandler(Node2D emittingRoom);
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
		collider = GetNode<CollisionShape2D>("Bounds").Shape as RectangleShape2D;
		GD.Print(collider);
		BodyEntered += (body) => { OnRoomEntered(this); };
		BodyExited += (body) => { OnRoomExited(this); };
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	//public override void _Process(double delta)
	//{
	//}

	public void OnRoomExited(Node2D body)
	{
		//GD.Print(body.Name + " exited");
		EmitSignal(nameof(PlayerExited), body);
	}

    public void OnRoomEntered(Node2D body)
    {
        //GD.Print(body.Name + " entered");
        EmitSignal(nameof(PlayerEntered), body);
    }
}
