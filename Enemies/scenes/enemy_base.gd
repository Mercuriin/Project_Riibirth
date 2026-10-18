extends CharacterBody2D
class_name EnemyBase

@export var attack : Attack

#@onready var hitbox: Hitbox = %Hitbox
@onready var hurtbox: Hurtbox = %Hurtbox
@onready var health_system: HealthSystem = %HealthSystem
@onready var animation_player: AnimationPlayer = $AnimationPlayer
@onready var animation_tree: AnimationTree = $AnimationTree
@onready var state_machine: AnimationNodeStateMachinePlayback = animation_tree.get("parameters/playback")

@export var spawn_transform : Transform2D

func _enemy_ready() -> void:
	pass

func _ready() -> void:
	#hitbox.configure(self, self, attack)
	#hitbox.setup_attack(attack)
	#hitbox.monitoring = true
	setup_signals()
	_enemy_ready()

func setup_signals():
	hurtbox.hit.connect(_on_hit)
	health_system.died.connect(_on_death)

func _on_hit(hit : HitContext):
	HitFeedbackManager.trigger_hit_feedback(
		hit.attack.hitlag_length, 
		hit.attack.shake_strength, 
		hit.attack.hitlag_length
	)
	health_system.damage(hit.attack.damage)

func _on_death():
	queue_free()

func spawn():
	global_transform = spawn_transform
	velocity = Vector2.ZERO
	health_system.set_health(health_system.max_health)
	#state = EnemyState.IDLE
	#target = null

func set_active(active : bool):
	set_physics_process(active)
	set_process(active)
