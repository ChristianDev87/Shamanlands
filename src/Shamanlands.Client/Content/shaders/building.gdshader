shader_type spatial;
render_mode world_vertex_coords, unshaded;

#include "res://shaders/color_space.gdshaderinc"
#include "res://shaders/curvature.gdshaderinc"

uniform sampler2D model_texture : source_color, filter_nearest;
// Whether transparent pixels are holes
uniform bool is_cutout = false;

// Fitted to the brightness of 82 building faces in two screenshots of the original
const float AMBIENT_LIGHT = 0.4;
const vec3 SUN_LIGHT = vec3(0.21, 0.22, -0.32);
const float DISTANCE_FALLOFF = 0.031;

// Moves the surface towards the camera, so that floors do not flicker on the terrain
const float DEPTH_OFFSET = 0.015;

const vec2 TILE_COUNT = vec2(8.0, 32.0);
const float HALF_PIXEL = 0.5 / 32.0;

varying vec2 map_position;
varying flat vec2 tile;
varying float brightness;

void vertex() {
	map_position = VERTEX.xz;
	tile = floor(UV * TILE_COUNT);
	brightness = AMBIENT_LIGHT + max(dot(normalize(NORMAL), SUN_LIGHT), 0.0);
	VERTEX = apply_object_curvature(VERTEX, MODEL_MATRIX[3].xyz);
	VERTEX += normalize(CAMERA_POSITION_WORLD - VERTEX) * DEPTH_OFFSET;
}

void fragment() {
	// Multisampling extrapolates the coordinates at the edges of a face, which would show the neighboring tile
	vec2 position_in_tile = clamp(UV * TILE_COUNT - tile, HALF_PIXEL, 1.0 - HALF_PIXEL);
	vec4 color = texture(model_texture, (tile + position_in_tile) / TILE_COUNT);
	if ((is_cutout && color.a < 0.5) || is_beyond_draw_distance(map_position)) {
		discard;
	}

	float shade = max(brightness - DISTANCE_FALLOFF * get_relative_depth(VERTEX, VIEW_MATRIX), 0.0);
	ALBEDO = color.rgb * srgb_to_linear(vec3(shade));
}
