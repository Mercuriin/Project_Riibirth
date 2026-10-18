extends Area2D
class_name Hitbox

@export var host: Node2D
@export var source: Node2D
var attack : Attack
var lifeforce_infused : bool = false

signal hit_connected
signal hit_body(body: Node2D)

func _ready() -> void:
	if host == null:
		host = get_parent()
	
	monitoring = false
	area_entered.connect(_on_hurtbox_entered)
	body_entered.connect(_on_body_entered)

func configure(hitbox_host : Node2D, hitbox_source : Node2D, attack_data : Attack, infused : bool = false) -> void:
	host = hitbox_host
	source = hitbox_source
	attack = attack_data
	lifeforce_infused = infused

#deprecated
func setup_attack(new_attack : Attack) -> void:
	attack = new_attack

func _on_hurtbox_entered(receiver: Area2D) -> void:
	var hurtbox := receiver as Hurtbox
	
	if hurtbox == null:
		return
	var hit = HitContext.new()
	
	hit.attack = attack
	hit.source = source
	hit.hit_position = (global_position + hurtbox.global_position) * 0.5
	hit.knockback_direction = host.global_position.direction_to(hurtbox.global_position)
	hit.lifeforce_infused = lifeforce_infused
	print("result before hit: ", HitResult.Type.keys()[hit.result])
	hurtbox.register_hit(hit)
	print("result after hit: ", HitResult.Type.keys()[hit.result])
	hit_connected.emit()

func _on_body_entered(body: Node2D) -> void:
	hit_body.emit(body)
