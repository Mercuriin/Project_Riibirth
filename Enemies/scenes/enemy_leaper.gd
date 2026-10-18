extends EnemyBase
class_name EnemyLeaper

@onready var hitbox: Hitbox = %Hitbox
@export var jump_velocity_y : float = -400.0
@export var jump_velocity_x : float = 300.0
@export var attack_distance : float = 160.0
@onready var player_detector: Area2D = $PlayerDetector

var gravity: float = ProjectSettings.get_setting("physics/2d/default_gravity")

var target : Node2D
var direction : int = 1

func _enemy_ready() -> void:
	player_detector.body_entered.connect(_on_player_detected)
	player_detector.body_exited.connect(_on_player_lost)
	hitbox.configure(self, self, attack)
	hitbox.monitoring = true

func _physics_process(delta: float) -> void:
	if not is_on_floor():
		velocity.y += gravity * delta
	else:
		velocity.x = move_toward(velocity.x, 0.0, 600.0 * delta)
	move_and_slide()

func face_target():
	if not target: return
	
	direction = sign(target.global_position.x - global_position.x)

func in_attack_distance() -> bool:
	if not target: return false
	return abs(target.global_position.x - global_position.x) < attack_distance

func attack_target():
	velocity = Vector2(jump_velocity_x * direction, jump_velocity_y);

func _on_player_detected(node : Node2D):
	var player = node as PlayerController
	if player == null: return
	
	target = player

func _on_player_lost(node : Node2D):
	var player = node as PlayerController
	if player == null: return
	
	target = null
