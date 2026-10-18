extends Node2D
class_name HealthSystem

@export var max_health: float = 100.0

var current_health: float

signal damaged(amount: float)
signal healed(amount: float)
signal died()
	
func _ready() -> void:
	current_health = max_health

func damage(amount: float) -> void:
	if amount <= 0.0:
		return

	current_health = maxf(current_health - amount, 0.0)
	damaged.emit(amount)

	if current_health <= 0.0:
		died.emit()

func heal(amount: float) -> void:
	if amount <= 0.0:
		return

	var previous := current_health
	current_health = minf(current_health + amount, max_health)

	if current_health > previous:
		healed.emit(current_health - previous)

func set_health(amount: float) -> void:
	current_health = clampf(amount, 0.0, max_health)

func is_dead() -> bool:
	return current_health <= 0.0
