using Godot;
using System;

public partial class FollowWindow_Camera2D : Camera2D
{
	[Export] public CharacterBody2D_Controller player;
	[Export] public float targetOffsetX = .3f;
	[Export] public float targetOffsetX_current = .3f;
	[Export] public float cameraForwardChangeThreshold = 64.0f;
	
	float lastCameraForwardChangePositionX;
	public override void _Ready()
	{
        lastCameraForwardChangePositionX = player.Position.X - cameraForwardChangeThreshold;
		player.forwardChangeEvent += OnPlayerChangedDirection;
    }

	public override void _Process(double delta)
	{		
		if (player.forward == -1)
		{
			if(player.Position.X < lastCameraForwardChangePositionX)
			{
				DragHorizontalOffset = -targetOffsetX_current;
				lastCameraForwardChangePositionX = player.Position.X + cameraForwardChangeThreshold;                
            }
        } 
		else
		{
            if (player.Position.X > lastCameraForwardChangePositionX)
            {
                DragHorizontalOffset = targetOffsetX_current;
                lastCameraForwardChangePositionX = player.Position.X - cameraForwardChangeThreshold;                
            } 
        }
    }

	void OnPlayerChangedDirection()
	{
		
	}
}
