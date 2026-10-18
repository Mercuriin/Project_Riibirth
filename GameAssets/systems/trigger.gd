extends Area2D
class_name Trigger

@export var receivers: Array[TriggerReceiver]

func _ready() -> void:
	area_entered.connect(activate)

func activate() -> void:
	for receiver in receivers:
		receiver.activate()
