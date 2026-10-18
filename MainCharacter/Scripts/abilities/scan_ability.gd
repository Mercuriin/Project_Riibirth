extends AbilityNode
class_name ScanAbility

@export var terrain: TileMapLayer
var scan_material: ShaderMaterial
@onready var scan_detector: Area2D = $ScanDetector

var scan_enabled : bool = false
var scanning: bool = false
var nearby_scannables : Array[Scannable] = []
var current_scannable : Scannable
var scan_progress : float = 0.0
var scan_duration : float = 2.0

var scan_pulse_duration : float = .6
var scan_pulse_distance : float = 640.0
var pulse_speed = scan_pulse_distance / scan_pulse_duration
var scan_elapsed : float = 0.0
var scan_grid_active : bool
var grid_lifetime : float = 5.0

signal scan_completed(scannable : Scannable)

# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	scan_detector.area_entered.connect(_on_scannable_entered)
	scan_detector.area_exited.connect(_on_scannable_exited)
	
	scan_material = terrain.material

func _process(delta: float) -> void:
	if scan_grid_active:
		scan_elapsed += delta
		var radius = min(scan_elapsed * _get_pulse_speed(), scan_pulse_distance)
		scan_material.set_shader_parameter("scan_radius", radius)
		scan_material.set_shader_parameter("scan_elapsed", scan_elapsed)
		
		if scan_elapsed > scan_pulse_duration + grid_lifetime:
			scan_grid_active = false
			scan_elapsed = scan_pulse_duration + grid_lifetime
	
func tick_update(delta) -> void:
	if not scan_enabled:
		return
		
	if current_scannable == null:
		return
	
	if scanning:
		scan_progress += delta
		print("scanning : ", scan_progress / scan_duration * 100, "%")
		if scan_progress >= scan_duration:
			_complete_scan()
	
	else:
		scan_progress = 0.0

func pulse_radius() -> void:
	scan_elapsed = 0.0
	scan_grid_active = true
	
	scan_material.set_shader_parameter(
		"scan_origin",
		player.global_position
	)
	
	scan_material.set_shader_parameter(
		"scan_radius",
		0.0
	)
	
	scan_material.set_shader_parameter(
		"scan_speed",
		_get_pulse_speed()
	)
	
	scan_material.set_shader_parameter(
		"grid_lifetime",
		grid_lifetime
	)
	
	scan_material.set_shader_parameter(
		"scan_pulse_distance",
		scan_pulse_distance
	)
	
func _get_pulse_speed() -> float:
	return scan_pulse_distance / scan_pulse_duration

func begin_scan() -> void:
	if not scan_enabled: return
	if current_scannable == null: return
	
	scanning = true
	scan_progress = 0.0
	
func cancel_scan() -> void:
	scanning = false
	scan_progress = 0.0
	

func activate() -> void:
	toggle()
	
func toggle() -> void:
	scan_enabled = !scan_enabled
	scan_detector.monitoring = scan_enabled
	if scan_enabled: pulse_radius()
	print("scan_mode active: ", scan_enabled)
	scan_progress = 0.0

func _complete_scan():
	scan_completed.emit(current_scannable)
	scanning = false
	scan_progress = 0.0

func select_next() -> void:
	if nearby_scannables.is_empty():
		return
	
	var index := nearby_scannables.find(current_scannable)
	index = (index + 1) % nearby_scannables.size()
	
	current_scannable = nearby_scannables[index]
	print("current scannable: ", current_scannable.scan_entry.title)

func select_previous() -> void:
	if nearby_scannables.is_empty():
		return
	
	var index := nearby_scannables.find(current_scannable)
	index = (index - 1) % nearby_scannables.size()
	
	current_scannable = nearby_scannables[index]
	print("current scannable: ", current_scannable.scan_entry.title)

func _on_scannable_entered(area : Area2D) -> void:
	var scannable = area as Scannable
	if scannable == null: return
	print("scannable captured: ", scannable.scan_entry.title)
	nearby_scannables.append(scannable)
	
	if current_scannable == null:
		current_scannable = scannable
	print("current scannable: ", current_scannable.scan_entry.title)

func _on_scannable_exited(area : Area2D) -> void:
	var scannable = area as Scannable
	if scannable == null: return
	print("scannable lost: ", scannable.scan_entry.title)
	nearby_scannables.erase(scannable)
	
	if current_scannable == scannable:
		current_scannable = (nearby_scannables[0] if not nearby_scannables.is_empty() else null)
	print("current scannable: ", null if current_scannable == null else current_scannable.scan_entry.title)
