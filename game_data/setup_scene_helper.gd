@tool
extends Node2D
class_name SetupSceneHelper

@export_tool_button("SAVE SPAWN POSITIONS")
var save_spawn_positions : Callable = Callable(self, "_apply_enemy_spawn_transforms")

func _apply_enemy_spawn_transforms():
	for enemy in get_tree().edited_scene_root.find_children("*", "EnemyBase", true, false):
		enemy.spawn_transform = enemy.global_transform
		print(enemy.name)
