extends Node2D
class_name Projectile

@export var speed : float = 600.0
@export var lifetime : float = 5.0

var direction : Vector2
var lifetime_remaining : float

@onready var hitbox : Hitbox = $Hitbox

func _ready():
	hitbox.hit_connected.connect(_on_hit_connected)
	hitbox.hit_body.connect(_on_hit_body)
	pass

func setup_projectile(attack : Attack, source : Node2D, projectile_direction : Vector2):
	direction = projectile_direction.normalized()
	lifetime_remaining = lifetime
	hitbox.configure(self, source, attack)
	hitbox.monitoring = true

func _physics_process(delta: float) -> void:
	lifetime_remaining -= delta
	if lifetime_remaining <= 0.0:
		_despawn()
		return
	_move(delta)

func _move(delta : float):
	global_position += direction * speed * delta

func _on_hit_connected():
	_despawn()

func _on_hit_body(body : Node2D):
	_despawn()
	pass

func _despawn():
	#play despawn particles/effects
	queue_free()
