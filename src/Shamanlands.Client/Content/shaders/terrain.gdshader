// Draws land and sea on the same mesh, as in the original. So there can be no gap between them
shader_type spatial;
render_mode world_vertex_coords, unshaded;

#include "res://shaders/color_space.gdshaderinc"
#include "res://shaders/curvature.gdshaderinc"
#include "res://shaders/terrain_color.gdshaderinc"
#include "res://shaders/water_color.gdshaderinc"

// Darkening per cell of distance, measured in six screenshots of the original
const float DISTANCE_FALLOFF = 0.034;

varying vec2 map_position;

void vertex() {
	map_position = VERTEX.xz;
	VERTEX = apply_curvature(VERTEX);
}

void fragment() {
	if (is_beyond_draw_distance(map_position)) {
		discard;
	}

	mat2 footprint = mat2(dFdx(map_position), dFdy(map_position));
	float detail = sample_detail(map_position);
	float depth = max(get_relative_depth(VERTEX, VIEW_MATRIX), 0.0);
	float brightness = max(1.0 - DISTANCE_FALLOFF * depth, 0.0);
	vec3 land_color = get_terrain_color(map_position, detail) * srgb_to_linear(vec3(brightness));
	vec3 water_color = get_water_color(map_position, footprint, sample_wave(map_position));
	ALBEDO = mix(water_color, land_color, get_land_coverage(map_position, detail));
}
