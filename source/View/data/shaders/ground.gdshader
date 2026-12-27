// Colours the ground by height and slope
shader_type spatial;
render_mode world_vertex_coords;

#include "res://shaders/bent.gdshaderinc"
#include "res://shaders/ground_colour.gdshaderinc"

varying float height;
varying vec3 up;
varying vec2 place;

void vertex() {
	height = VERTEX.y;
	up = NORMAL;
	place = VERTEX.xz;
	VERTEX = bent(VERTEX);
}

void fragment() {
	// The colours are meant as one sees them, Godot reckons with light
	ALBEDO = pow(ground_colour(height, normalize(up).y, place), vec3(2.2));
	ROUGHNESS = 1.0;
	SPECULAR = 0.1;
}
