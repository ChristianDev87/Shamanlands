// Draws people and plants as flat images that face the camera

#include "res://shaders/curvature.gdshaderinc"
#include "res://shaders/sprite_animation.gdshaderinc"

uniform sampler2D atlas : source_color, filter_nearest;

const float CELL_SIZE = IMAGE_PIXELS;

// Moves the images towards the camera, so that they do not disappear in the terrain
const float DEPTH_OFFSET = 0.03;

varying vec2 map_position;
varying flat vec2 cell;
varying flat float is_mirrored;

vec2 get_pixel(vec2 uv) {
	if (is_mirrored > 0.5) {
		uv.x = 1.0 - uv.x;
	}

	return uv * CELL_SIZE;
}

vec4 sample_pixel(vec2 pixel) {
	if (any(lessThan(pixel, vec2(0.0))) || any(greaterThanEqual(pixel, vec2(CELL_SIZE)))) {
		return vec4(0.0);
	}

	return texelFetch(atlas, ivec2(cell * CELL_SIZE + floor(pixel)), 0);
}

void vertex() {
	float mirrored;
	cell = vec2(get_atlas_cell(INSTANCE_CUSTOM, MODEL_MATRIX[2].xyz, VIEW_MATRIX, mirrored));
	is_mirrored = mirrored;
	map_position = MODEL_MATRIX[3].xz;

	vec4 origin = VIEW_MATRIX * vec4(apply_curvature(MODEL_MATRIX[3].xyz), 1.0);
	vec3 position = origin.xyz + vec3(VERTEX.x, 0.0, 0.0) + get_up_direction(VIEW_MATRIX) * VERTEX.y;

	// Hands and knees reach below the feet. They lie on the ground in front of them
	float steepness = clamp(dot(-normalize(position), (VIEW_MATRIX * vec4(0.0, 1.0, 0.0, 0.0)).xyz), 0.15, 1.0);
	float distance_in_front = max(-VERTEX.y, 0.0) * sqrt(1.0 - steepness * steepness) / steepness;
	VERTEX = position * (1.0 - (DEPTH_OFFSET + distance_in_front * 1.3) / max(length(position), 1.0));
}
