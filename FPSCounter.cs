using Godot;
using System;
using System.Diagnostics.Metrics;

public partial class FPSCounter : Control
{
	[Export] public Label counter;

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		counter.Text = Engine.GetFramesPerSecond().ToString();
	}
}
