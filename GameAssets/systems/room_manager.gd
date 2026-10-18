extends Node2D
class_name RoomManager

var rooms : Array[Room2D] = []
var current_room : Room2D
var queued_room : Room2D
@export var starting_room : Room2D
@export var camera : Camera2D

func _ready():
	#camera = get_viewport().get_camera_2d()
	for c in get_children():
		var room = c as Room2D
		rooms.append(room)
		room.player_entered.connect(_on_room_entered)
		room.player_exited.connect(_on_room_exited)
	
	# initially "change" the room to setup the cameras correct position.
	current_room = starting_room
	_change_room()
	
func _change_room():
	camera.limit_bottom = current_room.position.y + current_room.dimensions.y / 2
	camera.limit_left = current_room.position.x - current_room.dimensions.x / 2
	camera.limit_right = current_room.position.x + current_room.dimensions.x / 2
	camera.limit_top = current_room.position.y - current_room.dimensions.y / 2
	
func _on_room_entered(room: Room2D):
	if room == current_room: return
	queued_room = room
	
func _on_room_exited(room: Room2D):
	if queued_room == null:
		return
	
	if room == queued_room:
		queued_room = null
		return
	
	if room == current_room:
		current_room = queued_room
		queued_room = null
		_change_room()
