// The sea, bent like the ground
shader_type spatial;
render_mode world_vertex_coords, cull_disabled;

#include "res://shaders/bent.gdshaderinc"
#include "res://shaders/grain.gdshaderinc"

varying vec2 place;

void vertex() {
	place = VERTEX.xz;
	VERTEX = bent(VERTEX);
}

void fragment() {
	float wave = grain(place + vec2(TIME * 0.5, 0.0), 1.0) * 0.6 + grain(place - vec2(0.0, TIME * 0.3), 2.0) * 0.4;
	ALBEDO = mix(vec3(0.008, 0.045, 0.12), vec3(0.02, 0.10, 0.20), wave);
	ALPHA = 0.88;
	ROUGHNESS = 0.35;
	SPECULAR = 0.3;
}
