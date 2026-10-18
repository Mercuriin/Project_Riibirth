extends Node

var _default_time_scale := 1.0

func trigger_hit_feedback(hitlag_duration : float, shake_strength : float, shake_duration : float) -> void:
	trigger_hitlag(hitlag_duration)
	trigger_camera_shake(shake_strength, shake_duration)
	pass

func trigger_hitlag(duration : float) -> void:
	Engine.time_scale = 0.0
	await get_tree().create_timer(duration, true, false, true).timeout
	Engine.time_scale = _default_time_scale
	
func trigger_camera_shake(strength : float, duration : float) -> void:
	var camera = get_viewport().get_camera_2d() as FollowCamera2D
	camera.shake(strength, duration)
	pass
