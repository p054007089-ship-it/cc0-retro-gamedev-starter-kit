@tool
extends EditorScript
# ==============================================================================
# Seamless Procedural PSX & PBR Texture Pack (40 Materials / 400 Maps)
# Written to Godot 4.x StandardMaterial3D specs (100% Pure Procedural Math, CC0 1.0)
#
# Usage in Godot 4 Editor:
#   1. Copy `textures/pbr_512/` and/or `textures/psx_128/` into `res://textures/`.
#   2. Open this script in the Godot Script Editor and press File -> Run (Ctrl+Shift+X).
#   3. Generates ready-to-use StandardMaterial3D `.tres` files with Albedo, Normal
#      (OpenGL +Y up), Roughness, AO, and Height/Parallax properly wired.
#      PSX 128px materials automatically enable TEXTURE_FILTER_NEAREST.
# ==============================================================================

const INPUT_ROOT := "res://textures"
const OUTPUT_ROOT := "res://materials"


func _run() -> void:
	var created := 0
	for tier in ["pbr_512", "psx_128"]:
		var tier_in := INPUT_ROOT.path_join(tier)
		var tier_out := OUTPUT_ROOT.path_join(tier)
		if not DirAccess.dir_exists_absolute(tier_in):
			continue
		DirAccess.make_dir_recursive_absolute(tier_out)

		var dir := DirAccess.open(tier_in)
		if dir == null:
			continue
		dir.list_dir_begin()
		var folder := dir.get_next()
		while folder != "":
			if dir.current_is_dir() and not folder.begins_with("."):
				if _build_material(tier_in.path_join(folder), tier_out.path_join(folder + ".tres"), tier == "psx_128"):
					created += 1
			folder = dir.get_next()
		dir.list_dir_end()

	print("[P7 PSX/PBR] Generated %d Godot 4 StandardMaterial3D resources in %s" % [created, OUTPUT_ROOT])


func _build_material(mat_dir: String, out_path: String, is_psx: bool) -> bool:
	var alb_path := mat_dir.path_join("albedo.png")
	if not ResourceLoader.exists(alb_path):
		return false

	var mat := StandardMaterial3D.new()
	mat.albedo_texture = load(alb_path)

	var nrm_path := mat_dir.path_join("normal.png")
	if ResourceLoader.exists(nrm_path):
		mat.normal_enabled = true
		mat.normal_texture = load(nrm_path)
		mat.normal_scale = 1.0

	var rgh_path := mat_dir.path_join("roughness.png")
	if ResourceLoader.exists(rgh_path):
		mat.roughness = 1.0
		mat.roughness_texture = load(rgh_path)
		mat.roughness_texture_channel = BaseMaterial3D.TEXTURE_CHANNEL_RED

	var ao_path := mat_dir.path_join("ao.png")
	if ResourceLoader.exists(ao_path):
		mat.ao_enabled = true
		mat.ao_texture = load(ao_path)
		mat.ao_texture_channel = BaseMaterial3D.TEXTURE_CHANNEL_RED
		mat.ao_light_affect = 0.65

	var hgt_path := mat_dir.path_join("height.png")
	if ResourceLoader.exists(hgt_path):
		mat.heightmap_enabled = true
		mat.heightmap_texture = load(hgt_path)
		mat.heightmap_scale = 2.5 if not is_psx else 1.5
		mat.heightmap_deep_parallax = not is_psx

	if is_psx:
		mat.texture_filter = BaseMaterial3D.TEXTURE_FILTER_NEAREST
	else:
		mat.texture_filter = BaseMaterial3D.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC

	var err := ResourceSaver.save(mat, out_path)
	return err == OK
