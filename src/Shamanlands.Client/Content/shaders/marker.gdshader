shader_type spatial;
render_mode world_vertex_coords;

#include "res://shaders/curvature.gdshaderinc"

uniform vec3 color : source_color;

varying vec2 map_position;

void vertex() {
	map_position = VERTEX.xz;
	VERTEX = apply_curvature(VERTEX);
}

void fragment() {
	if (is_beyond_draw_distance(map_position)) {
		discard;
	}

	ALBEDO = color;
	ROUGHNESS = 0.7;
}
