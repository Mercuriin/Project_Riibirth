extends CharacterBody2D
class_name EnemyStickyCrawler

@export var attack : Attack
@export var move_speed : float = 24.0
@export_enum("Right:1", "Left:-1") var initial_direction : int = 1

@onready var hitbox: Hitbox = %Hitbox
@onready var hurtbox: Hurtbox = %Hurtbox
@onready var health_system: HealthSystem = %HealthSystem
@onready var animation_player: AnimationPlayer = $AnimationPlayer
@onready var animation_tree: AnimationTree = $AnimationTree

@onready var surface_ray: RayCast2D = $SurfaceRay
@onready var look_ahead_surface_ray: RayCast2D = $LookAheadSurfaceRay
@onready var forward_ray: RayCast2D = $ForwardRay

var stick_force: float = ProjectSettings.get_setting("physics/2d/default_gravity")
var forward: Vector2 = Vector2.RIGHT
var surface_normal: Vector2 = Vector2.UP 

func _ready() -> void:
	forward = Vector2.RIGHT * initial_direction
	_adjust_rays()
	hitbox.configure(self, self, attack)
	#hitbox.setup_attack(attack)
	hitbox.monitoring = true
	setup_signals()
	
func _physics_process(delta: float) -> void:
	_move(delta)

func _move(delta : float):
	if forward_ray.is_colliding():
		_rotate_to_ascent()
		global_position = forward_ray.get_collision_point()
	
	if not surface_ray.is_colliding() and look_ahead_surface_ray.is_colliding():
		_rotate_to_descent()
	
	velocity = move_speed * forward
	
	velocity -= surface_normal * stick_force * delta
	
	move_and_slide()

func _rotate_to_ascent():
	rotate(-PI * initial_direction / 2)
	var temp = forward
	forward = surface_normal
	surface_normal = -temp

func _rotate_to_descent():
	rotate(PI * initial_direction / 2)
	var temp = forward
	forward = -surface_normal
	surface_normal = temp

func _adjust_rays():
	forward_ray.target_position.x = absf(forward_ray.target_position.x) * initial_direction
	look_ahead_surface_ray.position.x = abs(look_ahead_surface_ray.position.x) * initial_direction
	look_ahead_surface_ray.target_position.x = abs(look_ahead_surface_ray.target_position.x) * -initial_direction
	
func setup_signals():
	hurtbox.hit.connect(_on_hit)
	health_system.died.connect(_on_death)
	
func _on_hit(hit : HitContext):
	print("damaged for %d damage" % [hit.attack.damage] )
	HitFeedbackManager.trigger_hit_feedback(hit.attack.hitlag_length, hit.attack.shake_strength, hit.attack.hitlag_length)
	health_system.damage(hit.attack.damage)
	
func _on_death():
	queue_free()
