extends Node2D
class_name PickupSystem

@onready var pickup_detector: Area2D = $PickupDetector
@onready var player: PlayerController = $"../.."

func _ready() -> void:
	pickup_detector.area_entered.connect(on_pickup_entered)
	
func on_pickup_entered(area : Area2D) -> void:
	var pickup = area as PickupItem
	if pickup == null: return
	
	pickup.collect(player)
