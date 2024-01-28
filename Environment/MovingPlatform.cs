using Godot;
using System;
using System.Diagnostics;

public partial class MovingPlatform : AnimatableBody2D
{
	[Export] public PathFollow2D pathAnchor;
	float time;
	// Called when the node enters the scene tree for the filled every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        pathAnchor.ProgressRatio = MathF.Sin(time += (float)delta) / 2 + .5f;
        Position = pathAnchor.Position;
    }
}
