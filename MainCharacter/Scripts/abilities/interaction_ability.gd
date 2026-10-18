extends AbilityNode
class_name InteractionAbility

var current_interactable : Interactable

@onready var interaction_detector: Area2D = $InteractionDetector

func _ready() -> void:
	interaction_detector.area_entered.connect(_on_interactable_entered)
	interaction_detector.area_exited.connect(_on_interactable_exited)

func activate() -> void:
	if current_interactable: # and current_interactable.can_interact(player):
		current_interactable.interact(player)

func _on_interactable_entered(area : Area2D):
	var interactable = area as Interactable
	if interactable == null: return
	
	current_interactable = interactable
	
func _on_interactable_exited(area : Area2D):
	if area == current_interactable:
		current_interactable = null
