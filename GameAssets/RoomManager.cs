using Godot;
using MEC;
using System;
using System.Collections.Generic;

public partial class RoomManager : Node2D
{
	Room[] rooms;
	[Export] public Room currentRoom;
	Room queuedRoom;
	[Export] public Camera2D camera;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		rooms = new Room[GetChildCount()];
		for (int i = 0; i < rooms.Length; i++)
		{
			rooms[i] = GetChild<Room>(i);
		}


        foreach (Room room in rooms)
        {
			room.PlayerEntered += (room) => { OnRoomEntered(room); };
			room.PlayerExited += (room) => { OnRoomExited(room); };
			//Connect("PlayerEntered", new Callable(this, MethodName.OnRoomEntered));
        }
		ChangeRoom();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{

	}	

	void ChangeRoom()
	{
		if (camera == null) return;
		GD.Print("changed to: ", currentRoom.Name);
        camera.LimitBottom = (int) currentRoom.Position.Y + (int)currentRoom.collider.Size.Y / 2;
		camera.LimitLeft = (int) currentRoom.Position.X - (int)currentRoom.collider.Size.X / 2;
		camera.LimitRight = (int)currentRoom.Position.X + (int)currentRoom.collider.Size.X / 2;
		camera.LimitTop = (int)currentRoom.Position.Y - (int)currentRoom.collider.Size.Y / 2;
		Timing.RunCoroutine(RoomTransitionCoroutine());
    }

	public void OnRoomExited(Node2D room)
	{        
		if (room == queuedRoom) return;

        GD.Print(queuedRoom.Name, " entered");
        currentRoom = queuedRoom;
		queuedRoom = null;
		ChangeRoom();
    }

	public void OnRoomEntered(Node2D room) 
	{		
        GD.Print(room.Name, " queued");
		queuedRoom = room as Room;
    }

	IEnumerator<double> RoomTransitionCoroutine()
	{
        int targetTransitionTimeInFrames = (int)Engine.GetFramesPerSecond() / 5;

		camera.PositionSmoothingEnabled = false;
        //for (int i = 0; i < targetTransitionTimeInFrames; i++)
		//{
			yield return Timing.WaitForOneFrame;
		//}
        camera.PositionSmoothingEnabled = true;
    }
}
