extends Node2D
class_name WeaponBase

@export var player : PlayerController
@export var hitbox : Hitbox
@export var weapon_name : String
#region Attacks
@export var attack_string_forward : Array[Attack]
@export var attack_up : Attack
@export var attack_down : Attack
@export var attack_forward_airial : Attack
@export var attack_up_airial : Attack
@export var attack_down_airial : Attack
@export var attack_special : Attack
@export var attack_combo_time : float = 1.0

#region UI
@export var model : Sprite2D

#region Combo-logic
var attack_string_count : int = 2
var attack_string_current : int = 1
var attack_combo_time_current : float = 0.0

#region Animation
var animator : AnimationTree
var state_machine : AnimationNodeStateMachinePlayback

signal hit_connected

func _ready() -> void:
	animator = $"../../AnimationTree"
	state_machine = animator.get("parameters/playback")
	attack_string_count = attack_string_forward.size()
	hitbox.hit_connected.connect(_on_hit_connected)

func _process(delta: float) -> void:
	cooldown_attack_string(delta)

func atk_forward() -> void:
	var attack_idx = attack_string_current - 1
	#setup_attack(attack_string_forward[attack_idx])
	setup_attack(attack_string_forward[attack_idx])
	#hitbox.configure(player, player, attack_string_forward[attack_idx])
	state_machine.travel("%s/Forward_0%s" % [weapon_name, attack_string_current])

func atk_up() -> void:
	setup_attack(attack_up)
	#setup_attack(attack_up)
	#hitbox.configure(player, player, attack_up)
	state_machine.travel("%s/Up" % [weapon_name])

func atk_down() -> void:
	setup_attack(attack_down)
	#setup_attack(attack_down)
	#hitbox.configure(player, player, attack_down)
	state_machine.travel("%s/Down" % [weapon_name])

func atk_forward_airial() -> void:
	setup_attack(attack_forward_airial)
	#setup_attack(attack_forward_airial)
	#hitbox.configure(player, player, attack_forward_airial)
	state_machine.travel("%s/Forward_Airial" % [weapon_name])

func atk_up_airial() -> void:
	setup_attack(attack_up_airial)
	#setup_attack(attack_up_airial)
	#hitbox.configure(player, player, attack_up_airial)
	state_machine.travel("%s/Up_Airial" % [weapon_name])

func atk_down_airial() -> void:
	setup_attack(attack_down_airial)
	#setup_attack(attack_down_airial)
	#hitbox.configure(player, player, attack_down_airial)
	state_machine.travel("%s/Down_Airial" % [weapon_name])

func atk_special() -> void:
	setup_attack(attack_special)
	#setup_attack(attack_special)
	#hitbox.configure(player, player, attack_special)
	state_machine.travel("%s/Special" % [weapon_name])

func cooldown_attack_string(delta : float) -> void:
	attack_combo_time_current = maxf(attack_combo_time_current - delta, 0.0)
	if attack_combo_time_current <= 0.0:
		attack_string_current = 1

func setup_attack(attack : Attack) -> void:
	#hitbox.setup_attack(attack)
	var infused = player.capability_inventory.has_capability(Capability.INFUSE)
	hitbox.configure(player, player, attack, infused)

func dodge() -> void:
	state_machine.travel("%s/Dodge" % [weapon_name])

func parry() -> void:
	state_machine.travel("%s/Parry" % [weapon_name])

func advance_attack_string() -> void:
	attack_combo_time_current = attack_combo_time
	attack_string_current = (attack_string_current % attack_string_count) + 1
	
func _on_hit_connected():
	hit_connected.emit()
