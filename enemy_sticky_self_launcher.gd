extends EnemyBase
class_name EnemyStickySelfLauncher


@export var launch_velocity : float = 500.0
@export var attack_distance : float = 600.0
@export var starting_normal : Vector2 = Vector2.UP
@export var min_launch_y : float = 0.2

@onready var player_detector: Area2D = $PlayerDetector
@onready var hitbox: Hitbox = %Hitbox

var gravity: float = ProjectSettings.get_setting("physics/2d/default_gravity")
var direction : Vector2 = Vector2.RIGHT

var attached : bool = true
var surface_normal : Vector2 = Vector2.UP
var state : int = EnemyState.IDLE
var target : Node2D

func _enemy_ready() -> void:
	player_detector.body_entered.connect(_on_player_detected)
	player_detector.body_exited.connect(_on_player_lost)
	hitbox.configure(self, self, attack)
	hitbox.monitoring = true
	_attach_to_surface(starting_normal)
	state_machine.state_finished.connect(_on_state_finished)

func _process(delta: float) -> void:
	match state:
		EnemyState.IDLE:
			if target:
				_set_state(EnemyState.ALERT)
			pass
		EnemyState.ALERT:
			if not target:
				_set_state(EnemyState.IDLE)
			elif in_attack_distance():
				_set_state(EnemyState.ATTACK)
		EnemyState.ATTACK:
			pass
	pass

func _physics_process(delta: float) -> void:
	if attached: return
	
	move_and_slide()
	
	if get_slide_collision_count() > 0:
		var collision = get_slide_collision(0)
		var impact_point = collision.get_position()
		var normal = collision.get_normal()
		global_position = impact_point + normal
		_attach_to_surface(normal)

func _attach_to_surface(normal : Vector2) -> void:
	attached = true
	velocity = Vector2.ZERO
	surface_normal = normal
	rotation = surface_normal.angle() + PI / 2.0

func aim_at_target():
	if not target: return
	var player = target as PlayerController
	if not player: return
	# add logic for potential in-fighting
	direction = global_position.direction_to(player.get_center_position())
	
	if surface_normal == Vector2.UP:
		direction.y = min(direction.y, -min_launch_y)
		direction = direction.normalized()

func in_attack_distance() -> bool:
	if not target: return false
	return global_position.distance_to(target.global_position) < attack_distance

func attack_target():
	attached = false
	velocity = direction * launch_velocity;

func _set_state(new_state : int):
	if state == new_state: return
	state = new_state
	
	match state:
		EnemyState.IDLE:
			state_machine.travel("idle")
		EnemyState.ALERT:
			state_machine.travel("alert")
		EnemyState.ATTACK:
			state_machine.travel("attack")

func _on_player_detected(node : Node2D):
	var player = node as PlayerController
	if player == null: return
	
	target = player

func _on_player_lost(node : Node2D):
	var player = node as PlayerController
	if player == null: return
	
	target = null

func _on_state_finished(animation_state : StringName):
	if animation_state == &"attack":
		if target:
			_set_state(EnemyState.ALERT)
		else:
			_set_state(EnemyState.IDLE)
