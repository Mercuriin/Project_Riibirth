extends Area2D
class_name Interactable

@export var interaction_text := "Interact"
@export var button_prompt : Sprite2D
@export var required_capability : StringName

func can_interact(player : PlayerController) -> bool:
	if required_capability.is_empty(): return true
	return player.has_capability(required_capability)
	
func interact(player : PlayerController) -> void:
	if can_interact(player):
		print("Interacted with %s" % [name])

func on_area_entered() -> void:
	highlight(true)

func on_area_exited() -> void:
	highlight(false)

func highlight(b : bool) -> void:
	pass
