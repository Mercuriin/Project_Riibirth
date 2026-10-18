extends Node2D
class_name LedgeClimbSystem

@export var player : PlayerController
@onready var climb_box: ShapeCast2D = $ClimbBox
@onready var ground_ray: RayCast2D = $ClimbBox/GroundRay
@export var roof_ray: RayCast2D

var climb_rays: Array[RayCast2D]
var ray_direction_x : float
var ray_offset_x : float
var climb_box_offset_x : float

func _ready() -> void:
	for ray in $LedgeRays.get_children():
		climb_rays.append(ray)
		# only assign the first time, since all rays share the same x values
		if climb_rays.size() == 1:
			ray_direction_x = ray.target_position.x
			ray_offset_x = ray.position.x
	climb_box_offset_x = climb_box.position.x
	player = $"../.."
	player.forward_changed.connect(_on_forward_changed)
	_on_forward_changed()
	
func tick_update(delta: float) -> void:
	scan_for_ledge()
	
	if is_ledge_climbing():
		player.velocity.x = 0.0
	
func handle_ledge_climb(delta: float) -> void:
	var min_y := -23.0
	var max_y := -64.0
	var move_speed := 320.0
#
	if player.is_on_wall():
		if climb_box.is_colliding():
			var temp := climb_box.position
			temp.y = move_toward(temp.y, max_y, delta * move_speed)
			climb_box.position = temp
		else:
			var temp := climb_box.position
			temp.y = move_toward(temp.y, min_y, delta * move_speed)
			climb_box.position = temp
#
			do_ledge_climb()

func scan_for_ledge() -> void:
	var min_y := -23.0
	var max_y := -69.0

	var temp := climb_box.position

	if climb_box.is_colliding():
		temp.y = max_y
		climb_box.position = temp

	elif ground_ray.is_colliding():
		temp.y = min(
			to_local(ground_ray.get_collision_point()).y
				- climb_box.shape.get_rect().size.y / 2.0,
			min_y
		)

		temp.y = max(temp.y, max_y) - 0.01
		climb_box.position = temp

		do_ledge_climb()

func do_ledge_climb() -> void:
	if not player.is_on_wall():
		return
	
	var interaction := handle_wall()

	if not player.is_on_floor() \
			and (interaction == LedgeInteraction.HEAD \
			or interaction == LedgeInteraction.SHOULDER):

		player.position += Vector2(
			player.collider.shape.get_rect().size.y / 4.0 * player.forward,
			climb_box.position.y
		)

		player.position.y = ground_ray.get_collision_point().y
		player.velocity.y = 0.0
		player.state_machine.start("Riin_LedgeClimb_Full")

	elif interaction == LedgeInteraction.HIP:
		player.position += Vector2(
			player.collider.shape.get_rect().size.y / 4.0 * player.forward,
			climb_box.position.y
		)

		player.position.y = ground_ray.get_collision_point().y
		player.velocity.y = 0.0
		player.state_machine.start("Riin_LedgeClimb_Hip")

	elif interaction == LedgeInteraction.FOOT \
			or interaction == LedgeInteraction.KNEE:

		player.position += Vector2(
			player.collider.shape.get_rect().size.y / 4.0 * player.forward,
			climb_box.position.y
		)

		player.position.y = ground_ray.get_collision_point().y
		player.velocity.y = 0.0
		player.state_machine.start("Riin_LedgeStep")

func is_wall_sticking() -> bool:
	return handle_wall() == LedgeInteraction.STICK

func handle_wall() -> LedgeInteraction:
	var can_wall_stick := true

	for ray in climb_rays:
		if not ray.is_colliding():
			can_wall_stick = false
			break

	if can_wall_stick:
		return LedgeInteraction.STICK

	if climb_rays[0].is_colliding():
		return LedgeInteraction.HEAD
	elif climb_rays[1].is_colliding():
		return LedgeInteraction.SHOULDER
	elif climb_rays[2].is_colliding():
		return LedgeInteraction.HIP
	elif climb_rays[3].is_colliding():
		return LedgeInteraction.KNEE
	elif climb_rays[4].is_colliding():
		return LedgeInteraction.FOOT

	return LedgeInteraction.NONE

func is_ledge_climbing() -> bool:
	var current_node := player.state_machine.get_current_node()

	return current_node == "Riin_LedgeClimb_Full" \
		or current_node == "Riin_LedgeClimb_Hip" \
		or current_node == "Riin_LedgeStep"

func _on_forward_changed():
	var dir = player.forward
	for ray in climb_rays:
		ray.position.x = ray_offset_x * dir
		ray.target_position.x = ray_direction_x * dir
	climb_box.position.x = climb_box_offset_x * dir

enum LedgeInteraction {
	HEAD,
	SHOULDER,
	HIP,
	KNEE,
	FOOT,
	STICK,
	NONE
}
