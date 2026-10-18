extends AbilityNode
class_name DodgeAbility

@export var dodge_velocity : float = 500.0

func activate() -> void:
	player.target_speed = dodge_velocity
	player.state_machine.start("Riin_DodgeRoll")
