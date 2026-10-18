extends Node2D
class_name ProjectileLauncher

@export var projectile_scene: PackedScene

func fire(attack : Attack, source : Node2D, direction : Vector2):
	if projectile_scene == null:
		return
	
	var projectile : Projectile 
	projectile = projectile_scene.instantiate() as Projectile
	get_tree().current_scene.add_child(projectile)
	projectile.global_position = global_position
	projectile.setup_projectile(attack, source, Vector2.RIGHT * direction)
