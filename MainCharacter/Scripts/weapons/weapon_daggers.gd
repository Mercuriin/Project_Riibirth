extends WeaponBase
class_name WeaponDaggers

@export var swap_finesse_talent : bool

func _ready() -> void:
	super._ready()

func _process(delta: float) -> void:
	super._process(delta)
	if swap_finesse_talent:
		player.weapon_system.current_second_weapon.cooldown_attack_string(delta)

func advance_attack_string() -> void:
	super.advance_attack_string()
	if swap_finesse_talent && attack_string_current < player.weapon_system.current_second_weapon.attack_string_count:
		player.weapon_system.current_second_weapon.advance_attack_string()
