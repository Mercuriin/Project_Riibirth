extends Node2D
class_name CapabilityInventory

@export var capabilities: Array[StringName] = []

func add_capability(capability: StringName) -> void:
	if capability not in capabilities:
		capabilities.append(capability)
	
func has_capability(capability: StringName) -> bool:
	return capability in capabilities

func remove_capability(capability: StringName) -> void:
	capabilities.erase(capability)
