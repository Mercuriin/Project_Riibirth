using Godot;
using MEC;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public partial class GameManager : Node2D
{
	float cameraZoom;
	[Export] public float zoomValue_default;
	[Export] public float zoomValue_min;
	[Export] public float zoomValue_max;
	[Export(PropertyHint.Range, "0.001,1,")] public float zoom_speed;
	[Export] public Camera2D mainCamera;
	CharacterBody2D_Controller player;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		//GD.Print(Engine.GetFramesPerSecond());
	}

	public IEnumerator<double> Camera_ZoomIn()
	{
		Vector2 increment = new Vector2(zoom_speed, zoom_speed);
		while (mainCamera.Zoom.X < zoomValue_max)
		{
			mainCamera.Zoom += increment;
			yield return Timing.WaitForOneFrame;
		}
		mainCamera.Zoom = new Vector2(zoomValue_max, zoomValue_max);
	}
	public IEnumerator<double> Camera_ZoomOut()
	{
		Vector2 decrement = new Vector2(zoom_speed, zoom_speed);
		while (mainCamera.Zoom.X > zoomValue_min)
		{
			mainCamera.Zoom -= decrement;
			yield return Timing.WaitForOneFrame;
		}
		mainCamera.Zoom = new Vector2(zoomValue_min, zoomValue_min);
	}
}
