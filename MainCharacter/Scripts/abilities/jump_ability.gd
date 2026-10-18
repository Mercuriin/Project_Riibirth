extends AbilityNode
class_name JumpAbility

@export var jump_velocity : float = -400.0
@export var min_jump_velocity : float = -200.0
@export var wall_jump_velocity : float = 400.0
@export var coyote_time : float = 0.2
@export var wall_climb_jump_velocity : float = 160.0
@export var air_jumps : int = 1
@export var footstool_time : float = 0.5

var air_jumps_used : int = 0
var coyote_time_ground_current : float = 0.0
var coyote_time_wall_current : float = 0.0

@export_group("Wall Handling")
@export var wall_stick_time_max: float = 3.0
@export var wall_stick_time_current: float = 3.0
@export var wall_unstick_time_max: float = 0.1
@export var wall_unstick_time_current: float = 0.1
@export var wall_stick_cooldown_max: float = 0.1
@export var wall_stick_cooldown_current: float = 0.1
@export var wall_slide_time: float = 2.0
@export var wall_slide_speed: float = 80.0

var jump_buffered = false
var can_footstool = false

func _ready() -> void:
	player.ground_touched.connect(func(): air_jumps_used = 0)
	await player.ready
	print(player.weapon_system)
	player.weapon_system.hit_connected.connect(_on_hit_connected)

func activate() -> void:
	jump_buffered = true

func deactivate() -> void:
	if player.movement_velocity.y <= min_jump_velocity:
		player.movement_velocity.y = min_jump_velocity

func tick_update(delta) -> void:
	#if player.is_on_floor(): 
		#air_jumps_current = 0
	update_coyote_time(delta)
	  
	if not player.is_on_floor() and wall_jump_unlocked():
		if player.ledge_climb_system.is_wall_sticking():
			handle_wall_stick(delta)
	
	if jump_buffered: 
		try_jump()

func try_jump() -> void:
	jump_buffered = false
	if can_wall_jump():
		print("wall jump")
		wall_jump()
		return
	if can_ground_jump():
		print("ground jump")
		ground_jump()
		return
	if can_footstool:
		print("footstool jump")
		footstool_jump()
		return
	if can_air_jump():
		print("air jump")
		air_jump()
		return

func jump() -> void:
	player.movement_velocity.y = jump_velocity
	if player.state_machine.get_current_node() == "Riin_Jump_Land" \
			or player.movement_velocity.x != 0.0:
		player.animator.advance(player.state_machine.get_current_length())
		player.state_machine.start("Riin_Jump_Rise")
	elif player.ledge_climb_system.is_ledge_climbing():
		player.animator.advance(player.state_machine.get_current_length())
		player.state_machine.start("Riin_Jump_Rise")
		player.target_speed = player.speed
	else:
		player.state_machine.travel("Riin_Jump_Rise")

func can_wall_jump() -> bool:
	return wall_jump_unlocked() and not player.is_on_floor() and (player.is_on_wall_only() or coyote_time_wall_current > 0.0)
	
func can_air_jump() -> bool:
	return air_jump_unlocked() and not player.is_on_floor() and air_jumps_used < air_jumps
	
func can_ground_jump() -> bool:
	return player.is_on_floor() or coyote_time_ground_current > 0.0
	
#func can_footstool() -> bool:
	#return false

func air_jump_unlocked() -> bool:
	return player.capability_inventory.has_capability(Capability.AIR_JUMP)

func wall_jump_unlocked() -> bool:
	return player.capability_inventory.has_capability(Capability.WALL_JUMP)

func wall_jump() -> void:
	wall_unstick_time_current = 0.0

	player.movement_velocity.x = (
			wall_jump_velocity
			if player.input_direction.x == player.get_wall_normal().x
			else wall_climb_jump_velocity
		) * player.get_wall_normal().x
	jump()
	air_jumps_used = 0

func air_jump() -> void:
	air_jumps_used += 1
	player.movement_velocity.y = jump_velocity
	player.state_machine.travel("Riin_Jump_Footstool")
	#jump()

func footstool_jump() -> void:
	player.movement_velocity.y = jump_velocity
	player.state_machine.travel("Riin_Jump_Footstool")

func ground_jump() -> void:
	coyote_time_ground_current = 0.0
	jump()

func cancel_jump() -> void:
	if player.movement_velocity.y <= min_jump_velocity:
		player.movement_velocity.y = min_jump_velocity

	#jump_cancel = false

func update_coyote_time(delta : float) -> void:
	if not player.is_on_floor():
		coyote_time_ground_current = maxf(coyote_time_ground_current - delta, 0.0)
	else: 
		coyote_time_ground_current = coyote_time
	if not player.is_on_wall_only():
		coyote_time_wall_current = maxf(coyote_time_wall_current - delta, 0.0)
	else:
		coyote_time_wall_current = coyote_time
		
	
func handle_wall_stick(delta: float) -> void:
	if player.is_on_wall_only():
		if player.input_direction.x == player.get_wall_normal().x \
				and wall_unstick_time_current > 0.0:
			player.movement_velocity.x = 0.0
			wall_unstick_time_current -= delta
		else:
			wall_unstick_time_current = wall_unstick_time_max

		if wall_stick_time_current > 0.0:
			player.movement_velocity.y = 0.0

		wall_stick_time_current -= delta
	else:
		wall_stick_time_current = wall_stick_time_max

func _on_hit_connected():
	if player.is_on_floor(): return
	
	can_footstool = true
	print("footstool available")
	await get_tree().create_timer(footstool_time).timeout
	can_footstool = false
	print("footstool unavailable")

#func handle_wall() -> LedgeInteraction:
	#var can_wall_stick := true
#
	#for ray in climb_rays:
		#if not ray.is_colliding():
			#can_wall_stick = false
			#break
#
	#if can_wall_stick:
		#return LedgeInteraction.STICK
#
	#if climb_rays[0].is_colliding():
		#return LedgeInteraction.HEAD
	#elif climb_rays[1].is_colliding():
		#return LedgeInteraction.SHOULDER
	#elif climb_rays[2].is_colliding():
		#return LedgeInteraction.HIP
	#elif climb_rays[3].is_colliding():
		#return LedgeInteraction.KNEE
	#elif climb_rays[4].is_colliding():
		#return LedgeInteraction.FOOT
#
	#return LedgeInteraction.NONE
#func handle_jump(player  : PlayerController) -> void:
	#if player.is_on_wall_only() or coyote_time_wall_current > 0.0:
		#player.velocity.x = (
			#wall_jump_velocity
			#if player.input_direction.x == player.get_wall_normal().x
			#else wall_climb_jump_velocity
		#) * player.get_wall_normal().x
		#return
		#
	#if air_jumps_current < air_jumps:
		#air_jumps_current += 1
		#player.jump()
		#return
		#
	#if player.is_on_floor() or coyote_time_ground_current > 0.0:
		#jump()
		#return
	#elif can_footstool:
		#foot_stool()
		#can_footstool = false
		#print("jump footstool")
#
		#jump()
		#print("jump wall")
	
	#player.jump_start = false
