# sfx_pool_player.gd — Polyphonic SFX Pool w/ Organic Pitch Jitter (CC0)
# Written to Godot 4.x AudioStreamPlayer specifications.
# Drop wav/ or ogg/ into res://audio/sfx/ and attach this script to a Node.
extends Node
class_name SFXPoolPlayer

@export var pool_size: int = 8
@export var bus_name: StringName = &"Master"
@export var default_pitch_jitter: float = 0.06

var _players: Array[AudioStreamPlayer] = []
var _cursor: int = 0

func _ready() -> void:
	for i in range(pool_size):
		var p := AudioStreamPlayer.new()
		p.bus = bus_name
		add_child(p)
		_players.append(p)

func play_sfx(stream: AudioStream, volume_db: float = 0.0, pitch_jitter: float = -1.0) -> void:
	if stream == null or _players.is_empty():
		return
	var jitter := default_pitch_jitter if pitch_jitter < 0.0 else pitch_jitter
	var p := _players[_cursor]
	_cursor = (_cursor + 1) % _players.size()
	p.stream = stream
	p.volume_db = volume_db
	p.pitch_scale = randf_range(1.0 - jitter, 1.0 + jitter) if jitter > 0.0 else 1.0
	p.play()
