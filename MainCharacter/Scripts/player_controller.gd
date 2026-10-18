extends CharacterBody2D
class_name PlayerController

@export var speed: float = 160.0
var _target_speed: float = 160.0

var target_speed: float:
	get:
		return _target_speed
	set(value):
		_target_speed = value

@export var input_direction: Vector2

@export var acceleration_grounded: float = 15.0
@export var acceleration_airial: float = 5.0
@export var deceleration_grounded: float = 1200.0
@export var deceleration_airial: float = 200.0

@export var attacking: bool
@export var recovering: bool
@export var is_parrying: bool
@export var is_i_framing: bool
var hurt_iframes: bool = false

@export_group("Abilities")
@export var abilities : Array[AbilityNode]
@export var dodge_ability : AbilityNode
@export var jump_ability : AbilityNode
@export var interaction_ability : AbilityNode
@export var scan_ability : ScanAbility
var capabilities : Array[StringName] = []

@onready var ledge_climb_system: LedgeClimbSystem = $Systems/LedgeClimbSystem
@onready var health_system: HealthSystem = $Systems/HealthSystem
@onready var capability_inventory: CapabilityInventory = $Systems/CapabilityInventory
@onready var pickup_system: PickupSystem = $Systems/PickupSystem
@onready var hurtbox: Hurtbox = %Hurtbox

#var scale: Vector2
var gravity: float = ProjectSettings.get_setting("physics/2d/default_gravity")
@onready var weapon_system: WeaponSystem = $WeaponSystem
var animator: AnimationTree
var collider: CollisionShape2D
var state_machine: AnimationNodeStateMachinePlayback
@onready var sprite_renderer: Sprite2D = $VisualRoot/Sprite2D
@onready var visual_root: Node2D = $VisualRoot
@onready var center_position: Node2D = $VisualRoot/CenterPosition

var movement_velocity : Vector2 = Vector2.ZERO
var forward: int = 1
var forward_change: int = 1

var lock_direction: bool
var in_knockback: bool
var position_frozen: bool

#var jumps_left: int
var fall: bool
var was_grounded: bool
#var can_footstool: bool

var last_attack: String
var attack_string_counter: int = 0
var attack_string_count: int = 2

#var climb_rays: Array[RayCast2D] = []

var block_input_all : bool
var block_input_movement : bool
var block_input_combat : bool

signal forward_changed
signal ground_left
signal ground_touched

enum ControlState {DEFAULT, KNOCKBACK}
var control_state_current := ControlState.DEFAULT
var knockback_velocity := Vector2.ZERO
var hitstun_remaining := 0.0

func _ready() -> void:
	#super._ready()
	
	weapon_system = get_node("WeaponSystem")
	animator = get_node("AnimationTree")
	state_machine = animator.get("parameters/playback")
	collider = get_node("CollisionShape2D")

	animator.active = true

	#for child in collider.get_children():
		#if child is RayCast2D:
			#climb_rays.append(child)

	for ability in $Abilities.get_children():
		abilities.append(ability)
	
	hurtbox.hit.connect(_on_hit)
	health_system.died.connect(_on_death)
	ground_touched.connect(func(): movement_velocity.y = 0.0)
	add_to_group("player")

func _process(delta: float) -> void:
	if position_frozen:
		return
		
	animator.set(
		"parameters/Riin_Move/blend_position",
		absf(velocity.x)
	)

func _physics_process(delta: float) -> void:
	if position_frozen:
		return
	
	if not is_in_hitstun():
			process_movement(delta)
	process_knockback(delta)
	
	update_movement_input()
	adjust_direction()

	if not is_on_floor():
		movement_velocity.y += gravity * delta

	for ability in abilities:
		ability.tick_update(delta)
	
	velocity = movement_velocity + knockback_velocity
	
	ledge_climb_system.tick_update(delta)

	move_and_slide()
	update_ground_state()

func process_knockback(delta):
	hitstun_remaining -= delta
	#knockback_velocity.y += gravity * delta
	var knockback_decelatarion = 600.0
	
	knockback_velocity.x = move_toward(
		knockback_velocity.x,
		0.0,
		knockback_decelatarion * delta
	)
	
	if hitstun_remaining <= 0.0:
		hitstun_remaining = 0.0
		control_state_current = ControlState.DEFAULT
		#knockback_velocity = Vector2.ZERO

func process_movement(delta):
	update_movement_input()
	adjust_direction()
	
	target_speed = move_toward(
		target_speed,
		speed,
		delta * 4000.0
	)
	
	if input_direction != Vector2.ZERO:
		var target_velocity_x := input_direction.x * target_speed
	
		if is_on_floor():
			movement_velocity.x = lerp(
				movement_velocity.x,
				target_velocity_x,
				delta * acceleration_grounded
			)
		else:
			movement_velocity.x = lerp(
				movement_velocity.x,
				target_velocity_x,
				delta * acceleration_airial
			)
	else:
		var deceleration := (deceleration_grounded if is_on_floor() else deceleration_airial)
		movement_velocity.x = move_toward(
			movement_velocity.x,
			0.0,
			deceleration * delta
		)

func update_movement_input() -> void:
	if block_input_all or block_input_movement:
		input_direction = Vector2.ZERO
		return
	
	input_direction = Input.get_vector("left", "right", "up", "down")

func update_ground_state() -> void:
	var currently_grounded := is_on_floor()
	
	if currently_grounded and not was_grounded:
		ground_touched.emit()
	elif not currently_grounded and was_grounded:
		ground_left.emit()
		
	was_grounded = currently_grounded

func on_animation_finished(animation: StringName) -> void:
	if animation == "Riin_LedgeStep" \
			or animation == "Riin_LedgeClimb_Full" \
			or animation == "Riin_LedgeClimb_Hip":
		pass

func on_animation_started(animation: StringName) -> void:
	var anim_name := str(animation)
	anim_name = anim_name.trim_suffix("_??")

	var parts := anim_name.split("_")

	if parts.size() == 4 and parts[3] == "Forward":
		print("Forward Attack - Increase AttackString")

	if anim_name.begins_with("Riin"):
		print(anim_name)

#region Movement Base

func adjust_direction() -> void:
	#if lock_direction: return
	
	if input_direction.x < 0:
		set_forward(-1)
	elif input_direction.x > 0:
		set_forward(1)

func set_forward(value: int) -> void:
	if forward == value:
		return

	forward = value
	visual_root.scale.x = value
	#sprite_renderer.flip_h = (value < 0)
	forward_changed.emit()

#func adjust_direction() -> void:
	#if lock_direction:
		#return
#
	#if velocity.x < 0.0:
		#forward_change = -1
	#elif velocity.x > 0.0:
		#forward_change = 1
#
	#if forward != forward_change:
		#scale.x *= -1.0
		#forward = forward_change
		#forward_changed.emit()

func foot_stool() -> void:
	velocity.y = -400 #jump_velocity
	animator.advance(state_machine.get_current_length())
	state_machine.travel("Riin_Jump_Footstool")

#endregion

#region Combat

func attack(direction: Vector2) -> void:
	weapon_system.attack(direction, is_on_floor())

func parry() -> void:
	if is_on_floor():
		state_machine.travel("Riin_Parry")

func is_attack_over() -> bool:
	return attacking

func is_recovering() -> bool:
	return recovering

func hit_callback() -> void:
	print("hit")
	velocity.y = -300.0

func _on_hit(hit : HitContext) -> HitResult.Type:
	if hurt_iframes:
		return HitResult.Type.NONE
	
	if is_i_framing:
		return HitResult.Type.IFRAME
	
	if is_parrying:
		if hit.attack.heavy:
			animator.advance(state_machine.get_current_length())
			state_machine.travel("Riin_Parry_Sword_Knockback_Loop")
			#handle_knockback_async(hit.attack.knockback.x, hit.attack.knockback_duration)
			return HitResult.Type.PARRY
		else:
			#emit particles
			return HitResult.Type.PARRY
	
	health_system.damage(hit.attack.damage)
	HitFeedbackManager.trigger_hit_feedback(hit.attack.hitlag_length, hit.attack.shake_strength, hit.attack.hitlag_length)
	handle_knockback(hit.attack.knockback_strength, hit.attack.knockback_duration, hit.knockback_direction, hit.attack.launch_angle)
	start_hurt_iframes(0.5)
	
	return HitResult.Type.LIGHT if hit.attack.heavy else HitResult.Type.HEAVY
	
func handle_knockback(strength : float, duration : float, direction : Vector2, launch_angle : float):
	#var horizontal_direction = sign(direction.x)
	#var angle = deg_to_rad(clamp(launch_angle, 0.0, 90.0))
	#var knockback_direction = Vector2(horizontal_direction * cos(angle), -sin(angle)).normalized()
	#var knockback = knockback_direction * strength
	
	var horizontal_factor = abs(direction.x)
	var launch_angle_rad = deg_to_rad(lerp(90.0, launch_angle, horizontal_factor))
	var horizontal_direction = sign(direction.x)
	var knockback_direction = Vector2(horizontal_direction * cos(launch_angle_rad), -sin(launch_angle_rad))
	var knockback = knockback_direction * strength
	
	hitstun_remaining = duration
	knockback_velocity.x = knockback.x
	movement_velocity.x = 0.0
	movement_velocity.y = knockback.y

	control_state_current = ControlState.KNOCKBACK

func start_hurt_iframes(duration : float):
	hurt_iframes = true
	await get_tree().create_timer(duration).timeout
	hurt_iframes = false

func _on_death():
	pass

#func handle_hit(attack : Attack) -> HitResult.Type:
#
	#if is_i_framing:
		#return HitResult.Type.IFRAME
#
	#if is_parrying:
		#if attack.heavy:
			#animator.advance(state_machine.get_current_length())
			#state_machine.travel("Riin_Parry_Sword_Knockback_Loop")
			#handle_knockback_async(attack.knockback.x, attack.knockback_duration)
			#return HitResult.Type.PARRY
		#else:
			#return HitResult.Type.PARRY
#
	#if attack.heavy:
		#state_machine.travel("Riin_Hurt_Knockback_Start")
		#handle_knockback_async(attack.knockback.x * 1.5, attack.knockback_duration)
		#velocity.y = -200.0
#
		#if health_current <= 0:
			#handle_death()
#
		#super.handle_hit(attack)
#
		#return HitResult.Type.HEAVY
#
	#
	#handle_knockback_async(attack.knockback.x, attack.knockback_duration)
	#super.handle_hit(attack)
#
	#return HitResult.Type.LIGHT


#func slowmotion(length: float, strength: float) -> void:
	#strength = clampf(strength, 1.0, 100.0)
#
	#var target_slowmotion_time_in_frames := int(
		#Engine.get_frames_per_second() * length
	#)
#
	#var target_footstool_frames := target_slowmotion_time_in_frames / 2
#
	#Engine.time_scale = 1.0 / strength
#
	#for i in target_slowmotion_time_in_frames:
		#if not is_on_floor() and velocity.y > 0.0:
			#velocity.y = 0.0
#
		#if i >= target_footstool_frames:
			#can_footstool = true
#
		#await get_tree().process_frame
#
	#can_footstool = false
	#Engine.time_scale = 1.0


func cancel_knockback() -> void:
	# TODO: Replace with explicit coroutine/task cancellation if needed.
	in_knockback = false
	lock_direction = false
	block_input_all = false
	#InputManager.BlockInput_All = false

func freeze_position(value: bool) -> void:
	cancel_knockback()
	position_frozen = value

func is_in_knockback() -> bool:
	return hitstun_remaining > 0.0

func is_in_hitstun() -> bool:
	return hitstun_remaining > 0.0

#endregion

func get_center_position() -> Vector2:
	return center_position.global_position

func has_capability(capability : StringName):
	return capability_inventory.has_capability(capability)

func _unhandled_input(event: InputEvent) -> void:
	if block_input_all:
		return
	
	if event.is_action_pressed("attack"):
		if not block_input_combat:
			attack(input_direction)
		
	if event.is_action_pressed("parry"):
		if not block_input_combat:
			parry()
	
	if event.is_action_pressed("quickswap"):
		if not block_input_combat:
			weapon_system.quick_swap_weapon()
	
	if event.is_action_pressed("special"):
		if not block_input_combat:
			weapon_system.current_first_weapon.atk_special()
	
	if event.is_action_pressed("jump"):
		if not block_input_movement and jump_ability:
			jump_ability.activate()
			
	if event.is_action_released("jump"):
		if not block_input_movement and jump_ability:
			jump_ability.deactivate()
	
	if event.is_action_pressed("dodge") and dodge_ability:
		print("try dodge")
		if not block_input_movement:
			dodge_ability.activate()
	
	if event.is_action_pressed("interact") and interaction_ability:
		print("try interact")
		if not block_input_all:
			interaction_ability.activate()
		
	if event.is_action_pressed("scan_mode"):
		if not block_input_all:
			scan_ability.activate()
			pass
	if event.is_action_pressed("scan"):
		if not block_input_all:
			scan_ability.begin_scan()
	if event.is_action_released("scan"):
		if not block_input_all:
			scan_ability.cancel_scan()
	if event.is_action_pressed("scan_select_next") and event.get_action_strength("scan_select_next") == 1.0:
		scan_ability.select_next()
	if event.is_action_pressed("scan_select_previous") and event.get_action_strength("scan_select_previous") == 1.0:
		scan_ability.select_previous()
