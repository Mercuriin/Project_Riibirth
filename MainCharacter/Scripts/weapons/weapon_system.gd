extends Node2D
class_name WeaponSystem

@export var current_first_weapon: WeaponBase
@export var current_second_weapon: WeaponBase
@export var weapons: Array[WeaponBase] = []

@export var quickswap_cooldown_max: float = 0.0
@export var quickswap_cooldown_current: float = 0.0

#@export var lifeforce_infused: bool

signal hit_connected()

func _ready() -> void:
	weapons.clear()

	for child in get_children():
		if child is WeaponBase:
			weapons.append(child)
			child.hit_connected.connect(_on_hit_connected)

func _process(delta: float) -> void:
	quickswap_cooldown_current = maxf(quickswap_cooldown_current - delta, 0.0)

func attack(direction: Vector2, grounded: bool) -> void:
	if grounded:
		if direction.y < -0.5:
			current_first_weapon.atk_up()
		elif direction.y > 0.5:
			current_first_weapon.atk_down()
		else:
			current_first_weapon.atk_forward()
	else:
		if direction.y < -0.5:
			current_first_weapon.atk_up_airial()
		elif direction.y > 0.5:
			current_first_weapon.atk_down_airial()
		else:
			current_first_weapon.atk_forward_airial()

func quick_swap_weapon() -> void:
	print(quickswap_cooldown_current)

	if quickswap_cooldown_current > 0.0:
		return

	print("quickswap")

	var temp_weapon := current_first_weapon
	current_first_weapon = current_second_weapon
	current_second_weapon = temp_weapon

	quickswap_cooldown_current = quickswap_cooldown_max

func _on_hit_connected():
	hit_connected.emit()
