extends EnemyBase
class_name EnemyStationary

#@export var attack : Attack

@onready var hitbox: Hitbox = %Hitbox
#@onready var hurtbox: Hurtbox = %Hurtbox
#@onready var health_system: HealthSystem = %HealthSystem
#@onready var animation_player: AnimationPlayer = $AnimationPlayer
#@onready var animation_tree: AnimationTree = $AnimationTree

var is_dead = false
var gravity: float = ProjectSettings.get_setting("physics/2d/default_gravity")

func _enemy_ready() -> void:
	hitbox.configure(self, self, attack)
	#hitbox.setup_attack(attack)
	hitbox.monitoring = true
	#setup_signals()
	
func _physics_process(delta: float) -> void:
	if not is_on_floor():
		velocity.y += gravity * delta
	
	move_and_slide()

#func setup_signals():
	#hurtbox.hit.connect(_on_hit)
	#health_system.died.connect(_on_death)
	
#func _on_hit(hit : HitContext):
	#HitFeedbackManager.trigger_hit_feedback(hit.attack.hitlag_length, hit.attack.shake_strength, hit.attack.hitlag_length)
	#var final_damage = hit.attack.damage * (1.2 if hit.lifeforce_infused else 1.0)
	#print("damaged for %d damage from %s" % [final_damage, hit.source] )
	#hit.result = HitResult.Type.LIGHT
	#health_system.damage(final_damage)
	
#func handle_hit(hit : HitContext) -> HitResult.Type:
	#if is_dead: return HitResult.Type.NONE
	#
	#HitFeedbackManager.trigger_hit_feedback(hit.attack.hitlag_length, hit.attack.shake_strength, hit.attack.hitlag_length)
	#var final_damage = hit.attack.damage * (1.2 if hit.lifeforce_infused else 1.0)
	#print("damaged for %d damage from %s" % [final_damage, hit.source] )
	#health_system.damage(final_damage)
	#return HitResult.Type.HEAVY

#func _on_death():
	#is_dead = true
	#queue_free()
