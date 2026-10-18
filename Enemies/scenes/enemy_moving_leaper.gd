extends EnemyBase
class_name EnemyMovingLeaper

@onready var hitbox: Hitbox = %Hitbox
@export var jump_velocity_y : float = -400.0
@export var jump_velocity_x : float = 300.0
@export var move_speed : float = 80.0
@export var attack_distance : float = 160.0
@onready var player_detector: Area2D = $PlayerDetector

var gravity: float = ProjectSettings.get_setting("physics/2d/default_gravity")

var target : Node2D
var direction : int = 1
var turning : bool
var state : int = EnemyState.IDLE

func _enemy_ready() -> void:
	player_detector.body_entered.connect(_on_player_detected)
	player_detector.body_exited.connect(_on_player_lost)
	hitbox.configure(self, self, attack)
	hitbox.monitoring = true
	state_machine.state_finished.connect(_on_state_finished)

func _process(delta: float) -> void:
	_ai_process()

func _physics_process(delta: float) -> void:
	if not is_on_floor():
		velocity.y += gravity * delta
	else:
		if state == EnemyState.IDLE:
			_move()
		else:
			velocity.x = move_toward(velocity.x, 0.0, 600.0 * delta)
			
	move_and_slide()

func _ai_process():
	match state:
		EnemyState.IDLE:
			if target:
				_set_state(EnemyState.ALERT)
		
		EnemyState.ALERT:
			if not target:
				_set_state(EnemyState.IDLE)
			elif in_attack_distance():
				_set_state(EnemyState.ATTACK)
		
		EnemyState.ATTACK:
			# Animation driven logic
			# Attack state will be resolved by _on_state_finished
			pass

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

func _move():
	if turning: return
	if is_on_wall():# or not floor_ray.is_colliding():
		_turn_around()
	
	velocity.x = move_speed * direction

func _turn_around():
	direction *= -1
	#floor_ray.position.x *= -1
	turning = true
	await get_tree().create_timer(1).timeout
	turning = false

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

func _on_state_finished(animation_state : StringName):
	if animation_state == &"attack":
		if target:
			_set_state(EnemyState.ALERT)
		else:
			_set_state(EnemyState.IDLE)
