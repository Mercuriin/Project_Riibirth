@tool
extends Area2D
class_name Room2D

@onready var collision_shape_2d: CollisionShape2D = $CollisionShape2D
@onready var enemy_container: Node2D = $EnemyContainer

@export var dimensions : Vector2 : 
	get:
		return dimensions
	set(value):
		dimensions = value
		if Engine.is_editor_hint():
			set_dimension(value)

@export var camera_effects : Node2D

var enemies : Array[EnemyBase] = []

signal player_entered(room: Room2D)
signal player_exited(room: Room2D)

func _ready():
	if Engine.is_editor_hint():
		if collision_shape_2d and collision_shape_2d.shape:
			var shape := RectangleShape2D.new()
			collision_shape_2d.shape = shape;
			collision_shape_2d.shape.size = dimensions
	else:
		if !body_entered.is_connected(_on_player_entered):
			body_entered.connect(_on_player_entered)
		if !body_exited.is_connected(_on_player_exited):
			body_exited.connect(_on_player_exited)
		_setup_room()

func _setup_room():
	enemies.clear()
	for node in enemy_container.get_children():
		enemies.append(node)

func _on_player_entered(body: Node2D):
	if body.is_in_group("player"):
		player_entered.emit(self)
	
func _on_player_exited(body: Node2D):
	if body.is_in_group("player"):
		player_exited.emit(self)

func set_dimension(value: Vector2):
	print(value)
	if collision_shape_2d:
		$CollisionShape2D.shape.size = value
	
