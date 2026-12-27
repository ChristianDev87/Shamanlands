// Finds the image of an animated person or plant. INSTANCE_CUSTOM contains the first cell of the animation, the frames per
// direction, the ticks per frame and the offset in ticks

uniform int columns = 32;
// Whether there are images for five directions. The other three of the eight are mirrored
uniform bool is_directional = true;
uniform float tick_time = 0.0;

const int DIRECTIONS = 8;
const int STORED_DIRECTIONS = 5;

// Width of an image in cells and pixels
const float IMAGE_SIZE = 1.27;
const float IMAGE_PIXELS = 64.0;

// Leans the images towards the camera, measured in the original
const float LEAN = 0.6;

int get_direction(vec3 view_direction) {
	return int(round(atan(view_direction.x, view_direction.z) / TAU * float(DIRECTIONS))) & (DIRECTIONS - 1);
}

vec3 get_up_direction(mat4 view_matrix) {
	return normalize(mix((view_matrix * vec4(0.0, 1.0, 0.0, 0.0)).xyz, vec3(0.0, 1.0, 0.0), LEAN));
}

// Returns the cell in the atlas
ivec2 get_atlas_cell(vec4 animation, vec3 model_direction, mat4 view_matrix, out float is_mirrored) {
	int frame_count = max(int(animation.g), 1);
	int frame = int(floor((tick_time + animation.a) / max(animation.b, 1.0))) % frame_count;
	int index = int(animation.r) + frame;
	is_mirrored = 0.0;
	if (is_directional) {
		int direction = get_direction((view_matrix * vec4(normalize(model_direction), 0.0)).xyz);
		if (direction >= STORED_DIRECTIONS) {
			direction = DIRECTIONS - direction;
			is_mirrored = 1.0;
		}

		index += direction * frame_count;
	}

	return ivec2(index % columns, index / columns);
}
