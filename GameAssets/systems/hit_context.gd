class_name HitContext
extends RefCounted

var attack : Attack
var source : Node2D
var hit_position : Vector2
var knockback_direction : Vector2
var lifeforce_infused : bool
var result : HitResult.Type = HitResult.Type.NONE
