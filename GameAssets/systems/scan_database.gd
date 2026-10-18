@tool
extends Resource
class_name ScanDatabase

@export_dir var scan_directories: Array[String] = []
@export_category("Generated") 
@export var entries: Dictionary = {}
@export_category("Debug")
@export var entry_count: int: 
	get: return entries.size()
@export_tool_button("REBUILD DATABASE")
var rebuild_button : Callable = Callable(self, "rebuild")

func _init() -> void:
	print("Database initialized")

func rebuild() -> void:
	print("Rebuilding...")
	entries.clear()
	
	for directory in scan_directories:
		_scan_directory(directory)
	
	emit_changed()
	notify_property_list_changed()
	
func _scan_directory(path : String) -> void:
	var dir = DirAccess.open(path)
	
	if dir == null:
		push_warning("Could not open scan directory: " + path)
		return
	
	dir.list_dir_begin()
	
	var file_name = dir.get_next()
	
	while file_name != "":
		if not dir.current_is_dir():
			if file_name.ends_with(".tres") or file_name.ends_with(".res"):
				var resource_path = path.path_join(file_name)
				var entry = load(resource_path) as ScanEntry
				
				if entry:
					if entries.has(entry.id):
						push_error("Duplicate ScanEntry ID %d (%s)" % [entry.id, resource_path])
					else:
						entries[entry.id] = entry
		file_name = dir.get_next()
	dir.list_dir_end()
