extends Interactable
class_name InteractableTrigger

@export var receivers: Array[TriggerReceiver]
	
func interact(player) -> void:
	activate()

func activate() -> void:
	for receiver in receivers:
		receiver.activate()
