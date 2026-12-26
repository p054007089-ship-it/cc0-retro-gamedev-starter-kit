@tool
extends EditorScript
# Pixel Combat VFX & Particle Sprite Sheets (30 Animations)
# Written to Godot 4.x & Unity 2D Sprite specs.
# Zero hardcoded Godot resource UIDs — Godot 4 assigns real project UIDs automatically on import.
#
# Usage in Godot 4.x:
#   1. Copy the `sprites/` folder into your project (e.g. `res://vfx/sprites/`).
#   2. Set `SPRITE_DIR` and `OUTPUT_DIR` below if you placed sprites outside `res://sprites/`.
#   3. In the Script Editor, press Ctrl+Shift+X (File -> Run) to batch-build SpriteFrames `.tres` files.
#   4. Set your AnimatedSprite2D -> Texture -> Filter = Nearest for razor-sharp pixel art!

const SPRITE_DIR := "res://sprites"
const OUTPUT_DIR := "res://godot4"
const FRAME_SIZE := Vector2i(64, 64)
const DEFAULT_FPS := 12.0

const LOOPING_EFFECTS := [
	"18_wind_vortex",
	"22_buff_aura_rings",
	"29_portal_swirl",
]

func _run() -> void:
	var dir := DirAccess.open(SPRITE_DIR)
	if dir == null:
		push_error("PixelVFX Importer: Could not open sprite directory: " + SPRITE_DIR)
		return

	DirAccess.make_dir_recursive_absolute(ProjectSettings.globalize_path(OUTPUT_DIR))
	dir.list_dir_begin()
	var file_name := dir.get_next()
	var count := 0

	while file_name != "":
		if not dir.current_is_dir() and file_name.ends_with(".png"):
			var tex_path := SPRITE_DIR.path_join(file_name)
			var tex := ResourceLoader.load(tex_path) as Texture2D
			if tex != null:
				var base_name := file_name.get_basename()
				var frames_res := _build_sprite_frames(tex, base_name)
				var out_path := OUTPUT_DIR.path_join(base_name + ".tres")
				var err := ResourceSaver.save(frames_res, out_path)
				if err == OK:
					count += 1
				else:
					push_warning("Failed saving " + out_path + " (err " + str(err) + ")")
		file_name = dir.get_next()

	dir.list_dir_end()
	print("PixelVFX Importer: Generated ", count, " SpriteFrames resources in ", OUTPUT_DIR)


func _build_sprite_frames(sheet: Texture2D, effect_id: String) -> SpriteFrames:
	var sf := SpriteFrames.new()
	var anim_name := &"default"
	if not sf.has_animation(anim_name):
		sf.add_animation(anim_name)
	sf.set_animation_speed(anim_name, DEFAULT_FPS)
	sf.set_animation_loop(anim_name, effect_id in LOOPING_EFFECTS)

	var sheet_w := int(sheet.get_width())
	var frame_count := maxi(1, sheet_w / FRAME_SIZE.x)
	for i in range(frame_count):
		var atlas := AtlasTexture.new()
		atlas.atlas = sheet
		atlas.region = Rect2(i * FRAME_SIZE.x, 0, FRAME_SIZE.x, FRAME_SIZE.y)
		sf.add_frame(anim_name, atlas, 1.0)
	return sf
