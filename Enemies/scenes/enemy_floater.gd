extends EnemyBase
class_name EnemyFloater

@export var rise_velocity : float = 24.0
@export var gravity_multiplier : float = 0.01
@export var pulse_trigger_delta : float = 32.0

@onready var hitbox: Hitbox = %Hitbox

var start_height : float

var gravity: float = ProjectSettings.get_setting("physics/2d/default_gravity")

func _enemy_ready() -> void:
	start_height = global_position.y
	hitbox.configure(self, self, attack)
	hitbox.monitoring = true

func _physics_process(delta: float) -> void:  
	velocity.y += gravity * gravity_multiplier * delta
	
	if global_position.y > start_height + pulse_trigger_delta:
		rise()
		
	move_and_slide()

func rise():
	velocity.y = move_toward(velocity.y, -rise_velocity, 1.0)
