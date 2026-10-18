extends CharacterBody2D
class_name EnemyCrawler

@export var attack : Attack
@export var move_speed : float = 40.0

@onready var hitbox: Hitbox = %Hitbox
@onready var hurtbox: Hurtbox = %Hurtbox
@onready var health_system: HealthSystem = %HealthSystem
@onready var animation_player: AnimationPlayer = $AnimationPlayer
@onready var animation_tree: AnimationTree = $AnimationTree
@onready var floor_ray: RayCast2D = $FloorRay

var gravity: float = ProjectSettings.get_setting("physics/2d/default_gravity")
var forward: int = 1

var turning : bool

func _ready() -> void:
	hitbox.configure(self, self, attack)
	hitbox.monitoring = true
	setup_signals()
	
func _physics_process(delta: float) -> void:
	if not is_on_floor():
		velocity.y += gravity * delta
	
	_move()

func _move():
	if turning: return
	if is_on_wall() or not floor_ray.is_colliding():
		_turn_around()
	
	velocity.x = move_speed * forward
	move_and_slide()

func _turn_around():
	forward *= -1
	floor_ray.position.x *= -1
	turning = true
	await get_tree().create_timer(1).timeout
	turning = false

func setup_signals():
	hurtbox.hit.connect(_on_hit)
	health_system.died.connect(_on_death)
	
func _on_hit(hit : HitContext):
	print("damaged for %d damage" % [hit.attack.damage] )
	HitFeedbackManager.trigger_hit_feedback(hit.attack.hitlag_length, hit.attack.shake_strength, hit.attack.hitlag_length)
	health_system.damage(hit.attack.damage)
	
func _on_death():
	queue_free()
