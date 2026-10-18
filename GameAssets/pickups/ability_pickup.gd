extends PickupItem
class_name AbilityPickup

@export var capability : StringName

func collect(player : PlayerController) -> void:
	player.capability_inventory.add_capability(capability)
	print("collected: ", capability)
	queue_free()
