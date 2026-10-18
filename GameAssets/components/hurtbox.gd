extends Area2D
class_name Hurtbox

@onready var collision_shape: CollisionShape2D = $CollisionShape2D

#var receiver: Hurtable

signal hit(hit : HitContext)

#func _ready() -> void:
	#if hurtbox_owner == null:
		#hurtbox_owner = get_parent() as Hurtable

func register_hit(hit_context : HitContext): #-> HitResult.Type:
	hit.emit(hit_context)
	#return receiver.handle_hit(hit_context)

func set_disabled(disabled: bool) -> void:
	collision_shape.set_deferred("disabled", disabled)
