// Draws people and plants as flat images that face the camera. INSTANCE_CUSTOM contains the first cell of the animation,
// the frames per direction, the ticks per frame and the offset in ticks

#include "res://shaders/curvature.gdshaderinc"

uniform sampler2D atlas : source_color, filter_nearest;
uniform int columns = 32;
// Whether there are images for five directions. The other three of the eight are mirrored
uniform bool is_directional = true;
uniform float tick_time = 0.0;

const float CELL_SIZE = 64.0;
const int DIRECTIONS = 8;
const int STORED_DIRECTIONS = 5;

// Leans the images towards the camera, measured in the original
const float LEAN = 0.6;

// Moves the images towards the camera, so that they do not disappear in the terrain
const float DEPTH_OFFSET = 0.03;

varying vec2 map_position;
varying flat vec2 cell;
varying flat float is_mirrored;

int get_direction(vec3 view_direction) {
	return int(round(atan(view_direction.x, view_direction.z) / TAU * float(DIRECTIONS))) & (DIRECTIONS - 1);
}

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
	int frame_count = max(int(INSTANCE_CUSTOM.g), 1);
	int frame = int(floor((tick_time + INSTANCE_CUSTOM.a) / max(INSTANCE_CUSTOM.b, 1.0))) % frame_count;
	int index = int(INSTANCE_CUSTOM.r) + frame;
	is_mirrored = 0.0;
	if (is_directional) {
		int direction = get_direction((VIEW_MATRIX * vec4(normalize(MODEL_MATRIX[2].xyz), 0.0)).xyz);
		if (direction >= STORED_DIRECTIONS) {
			direction = DIRECTIONS - direction;
			is_mirrored = 1.0;
		}

		index += direction * frame_count;
	}

	cell = vec2(float(index % columns), float(index / columns));
	map_position = MODEL_MATRIX[3].xz;

	vec4 origin = VIEW_MATRIX * vec4(apply_curvature(MODEL_MATRIX[3].xyz), 1.0);
	vec3 up = normalize(mix((VIEW_MATRIX * vec4(0.0, 1.0, 0.0, 0.0)).xyz, vec3(0.0, 1.0, 0.0), LEAN));
	vec3 position = origin.xyz + vec3(VERTEX.x, 0.0, 0.0) + up * VERTEX.y;

	// Hands and knees reach below the feet. They lie on the ground in front of them
	float steepness = clamp(dot(-normalize(position), (VIEW_MATRIX * vec4(0.0, 1.0, 0.0, 0.0)).xyz), 0.15, 1.0);
	float distance_in_front = max(-VERTEX.y, 0.0) * sqrt(1.0 - steepness * steepness) / steepness;
	VERTEX = position * (1.0 - (DEPTH_OFFSET + distance_in_front * 1.3) / max(length(position), 1.0));
}
