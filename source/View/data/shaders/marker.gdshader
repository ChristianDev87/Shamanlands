// A pole or anything else in one colour, bent like the ground
shader_type spatial;
render_mode world_vertex_coords;
uniform vec3 colour : source_color;

#include "res://shaders/bent.gdshaderinc"

void vertex() {
	VERTEX = bent(VERTEX);
}

void fragment() {
	ALBEDO = colour;
	ROUGHNESS = 0.7;
}
