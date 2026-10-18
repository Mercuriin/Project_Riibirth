extends CharacterBody2D
class_name Hurtable

@export var health_max: float

var is_dead: bool = false
var health_current: float

signal damaged(attack : Attack)
signal died()

func _ready() -> void:
	health_current = health_max
	
func handle_hit(attack: Attack) -> HitResult.Type:
	if is_dead:
		return HitResult.Type.NONE

	health_current -= attack.damage
	
	if health_current <= 0:
		handle_death()
		
	return HitResult.Type.HEAVY if attack.heavy else HitResult.Type.LIGHT
	
func handle_death() -> void:
	if is_dead: return
	
	health_current = 0
	is_dead = true
	on_death()
	
func on_death() -> void:
	pass
	
func despawn() -> void:
	hide()
	set_process(false)
	set_process_input(false)
	set_physics_process(false)
	
func spawn() -> void:
	health_current = health_max
	is_dead = false
	show()
	set_process(true)
	set_process_input(true)
	set_physics_process(true)
