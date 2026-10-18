extends Camera2D
class_name FollowCamera2D

var shake_strength := 0.0
var shake_duration := 0.0
var shake_timer := 0.0

var base_offset := Vector2.ZERO
var shake_tween: Tween

func _ready() -> void:
	pass
	
func shake(strength : float, duration : float) -> void:
	if shake_tween:
		shake_tween.kill()
	
	var shake_strength = maxf(shake_strength, strength)
	var shake_tween = create_tween()
	shake_tween.set_ignore_time_scale(true)
	shake_tween.tween_method(
		_update_shake,
		shake_strength,
		0.0,
		duration
	)
	
	shake_tween.tween_callback(_reset_shake)
	
func _update_shake(strength : float) -> void:
	shake_strength = strength
	offset = base_offset + Vector2(
		randf_range(-strength, strength),
		randf_range(-strength, strength)
	)
	pass
	
func _reset_shake() -> void:
	offset = base_offset
	shake_tween = null
