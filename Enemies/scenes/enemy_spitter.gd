extends EnemyBase
class_name EnemySpitter

#@export var projectile_scene : PackedScene
@export var projectile_attack : Attack
@export var fire_cooldown : float = 2.0
@export_enum("Right:1", "Left:-1") var direction : int = 1

var fire_cooldown_current : float = 0.0

@onready var projectile_launcher: ProjectileLauncher = $ProjectileLauncher

func _ready() -> void:
	super._ready()
	fire_cooldown_current = fire_cooldown

func _process(delta: float) -> void:
	fire_cooldown_current -= delta
	if fire_cooldown_current <= 0.0:
		fire_cooldown_current = fire_cooldown
		projectile_launcher.fire(projectile_attack, self, Vector2.RIGHT * direction)

#func fire():
	#if projectile_scene == null:
		#return
	#
	#var projectile : Projectile 
	#projectile = projectile_scene.instantiate() as Projectile
	#get_tree().current_scene.add_child(projectile)
	#projectile.global_position = global_position
	#projectile.setup_projectile(projectile_attack, self, Vector2.RIGHT * direction)
